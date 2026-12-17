using Fantasy;
using Lockstep.Client;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ns
{
    [Serializable]
    public sealed class ReplayFileData
    {
        public int FormatVersion = 1;
        public int LogicFrameRate = 15;
        public int StartFrameID;
        public List<ReplayUnitStateData> InitialUnits = new();
        public List<ReplayFrameData> Frames = new();
    }

    [Serializable]
    public sealed class ReplayFrameData
    {
        public int FrameID;
        public List<ReplayCommandData> Commands = new();
        public List<ReplayPlayerEventData> PlayerEvents = new();
    }

    [Serializable]
    public sealed class ReplayCommandData
    {
        public long UnitId;
        public int CommandType;
        public int X;
        public int Y;
        public int Z;
    }

    [Serializable]
    public sealed class ReplayPlayerEventData
    {
        // 1 = joined, 2 = left
        public int EventType;
        public long UnitId;
        public string UserName;
        public Vector3 SpawnPosition;
    }

    [Serializable]
    public sealed class ReplayUnitStateData
    {
        public long UnitId;
        public string UserName;
        public Vector3 SpawnPosition;
        public Vector3 LogicPosition;
        public Vector3 LogicTargetPosition;
        public bool LogicHasTarget;
        public float LogicSpeed;
        public Vector3 ViewPosition;
        public Vector3 ViewTargetPosition;
        public bool ViewHasTarget;
        public float ViewSpeed;
    }

    /// <summary>
    /// Owns local replay recording and playback. Network handlers submit copied messages here;
    /// this component does not alter the live frame manager or unit manager.
    /// </summary>
    public sealed class ReplayManager : MonoBehaviour
    {
        public const int JoinEvent = 1;
        public const int LeaveEvent = 2;
        private const int ReplayFormatVersion = 1;

        public static ReplayManager Instance { get; private set; }
        public event Action PlaybackStarted;
        public event Action PlaybackFinished;

        private sealed class RosterEntry
        {
            public long UnitId;
            public string UserName;
            public Vector3 SpawnPosition;
        }

        private sealed class PlaybackUnit
        {
            public GameObject View;
            public Vector3 LogicPosition;
            public Vector3 LogicTargetPosition;
            public bool LogicHasTarget;
            public float LogicSpeed;
            public Vector3 ViewTargetPosition;
            public bool ViewHasTarget;
            public float ViewSpeed;
        }

        private readonly Dictionary<long, RosterEntry> _knownRoster = new();
        private readonly SortedDictionary<int, ReplayFrameData> _frames = new();
        private readonly Dictionary<long, PlaybackUnit> _playbackUnits = new();
        private ReplayFileData _recording;
        private ReplayFileData _playback;
        private int _lastRecordedFrameID;
        private int _playbackFrameIndex;
        private float _playbackAccumulator;
        private bool _isRecording;
        private bool _isPlaying;

        public string LastSavedPath { get; private set; }
        public bool IsRecording => _isRecording;
        public bool IsPlaying => _isPlaying;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            ClearPlaybackUnits();
        }

        private void Update()
        {
            if (!_isPlaying || _playback == null) return;

            float deltaTime = Time.unscaledDeltaTime;
            UpdatePlaybackViews(deltaTime);

            float frameDuration = 1f / Mathf.Max(1, _playback.LogicFrameRate);
            _playbackAccumulator += deltaTime;
            while (_isPlaying && _playbackAccumulator >= frameDuration)
            {
                _playbackAccumulator -= frameDuration;
                PlayNextFrame();
            }
        }

        /// <summary>
        /// Starts recording at the first frame boundary where the client has caught up with the server.
        /// The current logical state becomes the replay's initial snapshot.
        /// </summary>
        public void CollectFrames(G2C_FrameMessage message, int processedFrameID, Unit[] units)
        {
            if (message == null || message.Command == null) return;

            if (!_isRecording)
            {
                if (units == null || units.Length == 0 || processedFrameID < message.ServerFrameID) return;
                BeginRecording(processedFrameID, units);
                return;
            }

            var orderedFrames = message.Command
                .Where(frame => frame != null)
                .OrderBy(frame => frame.FrameID);

            foreach (var frame in orderedFrames)
            {
                if (frame.FrameID <= _recording.StartFrameID || frame.FrameID <= _lastRecordedFrameID)
                {
                    continue;
                }

                // The live frame manager accepts only complete consecutive frames. Mirror that rule
                // so the replay cannot contain a frame the client has not actually simulated.
                if (frame.FrameID > processedFrameID || frame.FrameID != _lastRecordedFrameID + 1)
                {
                    break;
                }

                ReplayFrameData recordedFrame = GetOrCreateFrame(frame.FrameID);
                foreach (var command in frame.Commands)
                {
                    recordedFrame.Commands.Add(new ReplayCommandData
                    {
                        UnitId = command.UnitId,
                        CommandType = command.CommandType,
                        X = command.X,
                        Y = command.Y,
                        Z = command.Z
                    });
                }

                // Empty-command frames are retained: movement still advances on each logic tick.
                _lastRecordedFrameID = frame.FrameID;
            }
        }

        public void CollectJoinRoster(G2C_UnitJoin message)
        {
            if (message == null) return;
            var incoming = new Dictionary<long, RosterEntry>();

            foreach (var item in message.Units)
            {
                var entry = new RosterEntry
                {
                    UnitId = item.UnitId,
                    UserName = item.UserName,
                    SpawnPosition = new Vector3(item.SpawnX / 10000f, item.SpawnY / 10000f, item.SpawnZ / 10000f)
                };
                incoming[entry.UnitId] = entry;

                if (_isRecording && message.EffectiveFrameID > _recording.StartFrameID && !_knownRoster.ContainsKey(entry.UnitId))
                {
                    AddPlayerEvent(message.EffectiveFrameID, new ReplayPlayerEventData
                    {
                        EventType = JoinEvent,
                        UnitId = entry.UnitId,
                        UserName = entry.UserName,
                        SpawnPosition = entry.SpawnPosition
                    });
                }
            }

            _knownRoster.Clear();
            foreach (var pair in incoming) _knownRoster[pair.Key] = pair.Value;
        }

        public void CollectLeaveRoster(G2C_UnitOff message)
        {
            if (message == null) return;
            var incomingIds = new HashSet<long>();
            foreach (var item in message.Units) incomingIds.Add(item.UnitId);

            if (_isRecording && message.EffectiveFrameID > _recording.StartFrameID)
            {
                foreach (var pair in _knownRoster)
                {
                    if (incomingIds.Contains(pair.Key)) continue;
                    AddPlayerEvent(message.EffectiveFrameID, new ReplayPlayerEventData
                    {
                        EventType = LeaveEvent,
                        UnitId = pair.Key,
                        UserName = pair.Value.UserName,
                        SpawnPosition = pair.Value.SpawnPosition
                    });
                }
            }

            foreach (long removedId in _knownRoster.Keys.Where(id => !incomingIds.Contains(id)).ToArray())
            {
                _knownRoster.Remove(removedId);
            }

            foreach (var item in message.Units)
            {
                if (_knownRoster.TryGetValue(item.UnitId, out var existing))
                {
                    existing.UserName = item.UserName;
                    existing.SpawnPosition = new Vector3(item.SpawnX / 10000f, item.SpawnY / 10000f, item.SpawnZ / 10000f);
                }
                else
                {
                    _knownRoster[item.UnitId] = new RosterEntry
                    {
                        UnitId = item.UnitId,
                        UserName = item.UserName,
                        SpawnPosition = new Vector3(item.SpawnX / 10000f, item.SpawnY / 10000f, item.SpawnZ / 10000f)
                    };
                }
            }
        }

        private void BeginRecording(int startFrameID, Unit[] units)
        {
            _frames.Clear();
            _recording = new ReplayFileData
            {
                FormatVersion = ReplayFormatVersion,
                LogicFrameRate = Mathf.RoundToInt(1f / FSManagerComment.LogicDeltaTime),
                StartFrameID = startFrameID
            };
            _lastRecordedFrameID = startFrameID;
            _knownRoster.Clear();

            foreach (var unit in units)
            {
                if (unit == null) continue;

                var logic = unit.GetComponent<ClientMoveLogicComponent>();
                var view = unit.GetComponent<ClientMoveViewComponent>();
                Vector3 viewPosition = unit.View != null ? unit.View.transform.position : unit.SpawnPosition;

                _recording.InitialUnits.Add(new ReplayUnitStateData
                {
                    UnitId = unit.UnitId,
                    UserName = unit.UserName,
                    SpawnPosition = unit.SpawnPosition,
                    LogicPosition = logic != null ? logic.LogicPosition : unit.SpawnPosition,
                    LogicTargetPosition = logic != null ? logic.TargetPosition : unit.SpawnPosition,
                    LogicHasTarget = logic != null && logic.HasTarget,
                    LogicSpeed = logic != null ? logic.Speed : 30f,
                    ViewPosition = viewPosition,
                    ViewTargetPosition = view != null ? view.TargetPosition : viewPosition,
                    ViewHasTarget = view != null && view.HasTarget,
                    ViewSpeed = view != null ? view.Speed : 30f
                });

                _knownRoster[unit.UnitId] = new RosterEntry
                {
                    UnitId = unit.UnitId,
                    UserName = unit.UserName,
                    SpawnPosition = unit.SpawnPosition
                };
            }

            _isRecording = true;
            LastSavedPath = null;
            Debug.Log($"回放录制开始：起始帧 {startFrameID}，玩家数 {_recording.InitialUnits.Count}");
        }

        private ReplayFrameData GetOrCreateFrame(int frameID)
        {
            if (!_frames.TryGetValue(frameID, out var frame))
            {
                frame = new ReplayFrameData { FrameID = frameID };
                _frames.Add(frameID, frame);
            }

            return frame;
        }

        private void AddPlayerEvent(int frameID, ReplayPlayerEventData playerEvent)
        {
            if (!_frames.TryGetValue(frameID, out var frame))
            {
                frame = new ReplayFrameData { FrameID = frameID };
                _frames.Add(frameID, frame);
            }

            frame.PlayerEvents.Add(playerEvent);
        }

        public bool FinishRecording()
        {
            if (!_isRecording || _recording == null) return false;

            _isRecording = false;
            _recording.Frames = _frames.Values
                .Where(frame => frame.FrameID <= _lastRecordedFrameID)
                .OrderBy(frame => frame.FrameID)
                .ToList();

            if (_recording.Frames.Count == 0)
            {
                Debug.LogWarning("没有收到录制起点之后的完整逻辑帧，未生成回放文件。");
                _recording = null;
                _frames.Clear();
                return false;
            }

            try
            {
                string directory = Path.Combine(Application.persistentDataPath, "FrameSyncReplays");
                Directory.CreateDirectory(directory);
                string fileName = $"Replay_{DateTime.Now:yyyyMMdd_HHmmss}_F{_recording.StartFrameID}-{_lastRecordedFrameID}.json";
                LastSavedPath = Path.Combine(directory, fileName);
                File.WriteAllText(LastSavedPath, JsonUtility.ToJson(_recording, true));
                Debug.Log($"回放已保存：{LastSavedPath}");
                _recording = null;
                _frames.Clear();
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"保存回放失败：{exception}");
                LastSavedPath = null;
                return false;
            }
        }

        public string[] GetReplayFiles()
        {
            string directory = Path.Combine(Application.persistentDataPath, "FrameSyncReplays");
            if (!Directory.Exists(directory)) return Array.Empty<string>();
            return Directory.GetFiles(directory, "Replay_*.json")
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .ToArray();
        }

        public bool StartPlayback(string path)
        {
            StopPlayback();

            try
            {
                _playback = JsonUtility.FromJson<ReplayFileData>(File.ReadAllText(path));
                if (_playback == null || _playback.FormatVersion != ReplayFormatVersion || _playback.Frames == null)
                {
                    Debug.LogError("回放文件格式不受支持或内容不完整。");
                    _playback = null;
                    return false;
                }

                foreach (var initialUnit in _playback.InitialUnits)
                {
                    CreatePlaybackUnit(initialUnit);
                }

                _playbackFrameIndex = 0;
                _playbackAccumulator = 0f;
                _isPlaying = true;
                PlaybackStarted?.Invoke();
                Debug.Log($"开始播放回放：{Path.GetFileName(path)}");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"读取回放失败：{exception}");
                _playback = null;
                ClearPlaybackUnits();
                return false;
            }
        }

        public void StopPlayback()
        {
            _isPlaying = false;
            _playback = null;
            _playbackAccumulator = 0f;
            _playbackFrameIndex = 0;
            ClearPlaybackUnits();
        }

        private void PlayNextFrame()
        {
            if (_playback == null || _playbackFrameIndex >= _playback.Frames.Count)
            {
                _isPlaying = false;
                SnapPlaybackViewsToLogic();
                PlaybackFinished?.Invoke();
                return;
            }

            ReplayFrameData frame = _playback.Frames[_playbackFrameIndex++];
            foreach (var playerEvent in frame.PlayerEvents)
            {
                if (playerEvent.EventType == JoinEvent)
                {
                    if (!_playbackUnits.ContainsKey(playerEvent.UnitId))
                    {
                        CreatePlaybackUnit(new ReplayUnitStateData
                        {
                            UnitId = playerEvent.UnitId,
                            UserName = playerEvent.UserName,
                            SpawnPosition = playerEvent.SpawnPosition,
                            LogicPosition = playerEvent.SpawnPosition,
                            LogicTargetPosition = playerEvent.SpawnPosition,
                            LogicSpeed = 30f,
                            ViewPosition = playerEvent.SpawnPosition,
                            ViewTargetPosition = playerEvent.SpawnPosition,
                            ViewSpeed = 30f
                        });
                    }
                }
                else if (playerEvent.EventType == LeaveEvent)
                {
                    RemovePlaybackUnit(playerEvent.UnitId);
                }
            }

            foreach (var command in frame.Commands)
            {
                if (command.CommandType != 1 || !_playbackUnits.TryGetValue(command.UnitId, out var unit)) continue;
                Vector3 target = new(command.X / 10000f, command.Y / 10000f, command.Z / 10000f);
                unit.LogicTargetPosition = target;
                unit.LogicHasTarget = true;
                unit.ViewTargetPosition = target;
                unit.ViewHasTarget = true;
            }

            float fixedDeltaTime = 1f / Mathf.Max(1, _playback.LogicFrameRate);
            foreach (var unit in _playbackUnits.Values)
            {
                if (!unit.LogicHasTarget) continue;
                unit.LogicPosition = Vector3.MoveTowards(unit.LogicPosition, unit.LogicTargetPosition, unit.LogicSpeed * fixedDeltaTime);
                if ((unit.LogicTargetPosition - unit.LogicPosition).sqrMagnitude <= 0.0001f)
                {
                    unit.LogicPosition = unit.LogicTargetPosition;
                    unit.LogicHasTarget = false;
                }
            }

            if (_playbackFrameIndex >= _playback.Frames.Count)
            {
                _isPlaying = false;
                SnapPlaybackViewsToLogic();
                PlaybackFinished?.Invoke();
            }
        }

        private void SnapPlaybackViewsToLogic()
        {
            foreach (var unit in _playbackUnits.Values)
            {
                if (unit.View == null) continue;
                unit.View.transform.position = unit.LogicPosition;
                unit.ViewTargetPosition = unit.LogicPosition;
                unit.ViewHasTarget = false;
            }
        }

        private void UpdatePlaybackViews(float deltaTime)
        {
            foreach (var unit in _playbackUnits.Values)
            {
                if (unit.View == null || !unit.ViewHasTarget) continue;
                Transform view = unit.View.transform;
                view.position = Vector3.MoveTowards(view.position, unit.ViewTargetPosition, unit.ViewSpeed * deltaTime);
                if ((unit.ViewTargetPosition - view.position).sqrMagnitude <= 0.0001f)
                {
                    view.position = unit.ViewTargetPosition;
                    unit.ViewHasTarget = false;
                }
            }
        }

        private void CreatePlaybackUnit(ReplayUnitStateData state)
        {
            if (_playbackUnits.ContainsKey(state.UnitId)) return;

            GameObject view = PlayerCreate.Instance.CreatePlayer(state.SpawnPosition);
            view.transform.position = state.ViewPosition;
            _playbackUnits.Add(state.UnitId, new PlaybackUnit
            {
                View = view,
                LogicPosition = state.LogicPosition,
                LogicTargetPosition = state.LogicTargetPosition,
                LogicHasTarget = state.LogicHasTarget,
                LogicSpeed = state.LogicSpeed > 0f ? state.LogicSpeed : 30f,
                ViewTargetPosition = state.ViewTargetPosition,
                ViewHasTarget = state.ViewHasTarget,
                ViewSpeed = state.ViewSpeed > 0f ? state.ViewSpeed : 30f
            });
        }

        private void RemovePlaybackUnit(long unitId)
        {
            if (!_playbackUnits.TryGetValue(unitId, out var unit)) return;
            if (unit.View != null) Destroy(unit.View);
            _playbackUnits.Remove(unitId);
        }

        private void ClearPlaybackUnits()
        {
            foreach (var unit in _playbackUnits.Values)
            {
                if (unit.View != null) Destroy(unit.View);
            }
            _playbackUnits.Clear();
        }
    }
}
