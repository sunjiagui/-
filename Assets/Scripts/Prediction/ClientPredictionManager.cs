using Fantasy;
using Lockstep.Client;
using System.Collections.Generic;
using UnityEngine;

namespace ns
{
    /// <summary>
    /// Runs a small local prediction window and reconciles it against server-assigned frames.
    /// Snapshots contain simulation state only; rendered transforms are never restored here.
    /// </summary>
    public sealed class ClientPredictionManager
    {
        private const int MaxPredictionLeadFrames = 8;
        private const int HistoryCapacity = 256;

        private sealed class InputRecord
        {
            public long Sequence;
            public long UnitId;
            public int CommandType;
            public int X;
            public int Y;
            public int Z;
            public int PredictedFrameID;

            public UnitFrameCommand ToProtocolCommand()
            {
                var command = UnitFrameCommand.Create();
                command.UnitId = UnitId;
                command.CommandType = CommandType;
                command.X = X;
                command.Y = Y;
                command.Z = Z;
                command.InputSequence = Sequence;
                return command;
            }
        }

        private struct UnitSnapshot
        {
            public Vector3 LogicPosition;
            public Vector3 TargetPosition;
            public bool HasTarget;
            public float Speed;
        }

        private readonly Dictionary<int, Dictionary<long, UnitSnapshot>> _snapshots = new();
        private readonly Dictionary<int, List<InputRecord>> _predictedInputsByFrame = new();
        private readonly Dictionary<long, InputRecord> _unconfirmedInputs = new();
        private int _confirmedFrameID;
        private long _nextInputSequence;
        private float _accumulator;

        public int PredictedFrameID { get; private set; }

        public void SetInitialFrame(int frameID)
        {
            if (_confirmedFrameID != 0 || frameID <= 0) return;
            _confirmedFrameID = frameID;
            PredictedFrameID = frameID;
        }

        /// <summary>
        /// 用户点击后收集指令，添加预测指令和未确认指令
        /// </summary>
        /// <param name="unitId"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public UnitFrameCommand CreatePredictedInput(long unitId, Vector3 target)
        {
            var input = new InputRecord
            {
                Sequence = ++_nextInputSequence,
                UnitId = unitId,
                CommandType = 1,
                X = Mathf.RoundToInt(target.x * 10000f),
                Y = Mathf.RoundToInt(target.y * 10000f),
                Z = Mathf.RoundToInt(target.z * 10000f),
                PredictedFrameID = Mathf.Max(_confirmedFrameID, PredictedFrameID) + 1
            };

            _unconfirmedInputs.Add(input.Sequence, input);//添加还没确认的指令
            AddPredictedInput(input);//添加预测指令
            return input.ToProtocolCommand();
        }

        /// <summary>
        /// 在网络管理器由update驱动 ，先赋值确认帧数和预测帧数，然后每66ms执行预测指令（这里就是客户端直接驱动用户输入，等服务器下发在回滚）
        /// </summary>
        /// <param name="elapsed"></param>
        /// <param name="confirmedFrameID"></param>
        /// <param name="units"></param>
        public void Advance(float elapsed, int confirmedFrameID, Unit[] units)
        {
            //先赋值确认帧数和预测帧数
            if (units == null || units.Length == 0) return;
            if (confirmedFrameID > _confirmedFrameID)
            {
                _confirmedFrameID = confirmedFrameID;
                if (PredictedFrameID < _confirmedFrameID) PredictedFrameID = _confirmedFrameID;
            }

            if (PredictedFrameID - _confirmedFrameID >= MaxPredictionLeadFrames) return;//预测大于确认8帧时不在

            //然后每66ms执行预测指令
            _accumulator += elapsed;
            while (_accumulator >= FSManagerComment.LogicDeltaTime &&
                   PredictedFrameID - _confirmedFrameID < MaxPredictionLeadFrames)
            {
                _accumulator -= FSManagerComment.LogicDeltaTime;
                SimulatePredictedFrame(++PredictedFrameID, units);
            }
        }

        ///对比预测帧和逻辑帧，对：继续走 错了：回滚->拿状态快照执行逻辑指令
        public void ReconcileFrames(IReadOnlyList<OneFrameAllUnitCommands> frames, Unit[] units, ref int confirmedFrameID)
        {
            if (frames == null || frames.Count == 0 || units == null) return;

            int firstFrameID = confirmedFrameID + 1;
            int previousPredictedFrameID = Mathf.Max(PredictedFrameID, confirmedFrameID);
            bool allOverlappingPredictionsMatch = true;
            bool hasOverlappingPrediction = false;
            //对比预测和逻辑信息，对比每次输入的预期产生帧和实际产生帧以及指令的内容是否有出入
            foreach (var frame in frames)
            {
                if (frame == null || frame.FrameID <= confirmedFrameID || frame.FrameID > previousPredictedFrameID) continue;
                hasOverlappingPrediction = true;
                if (!FrameMatchesPrediction(frame))
                {
                    allOverlappingPredictionsMatch = false;
                    break;
                }
            }

            if (hasOverlappingPrediction && allOverlappingPredictionsMatch)
            {
                foreach (var frame in frames)
                {
                    if (frame == null || frame.FrameID <= confirmedFrameID) continue;
                    if (frame.FrameID != confirmedFrameID + 1) break;

                    if (frame.FrameID > previousPredictedFrameID)
                    {
                        ApplyAuthoritativeCommands(frame, units);
                        SimulateUnits(units);
                    }
                    RemoveFrameHistory(frame.FrameID);
                    confirmedFrameID = frame.FrameID;
                    _confirmedFrameID = confirmedFrameID;
                    AcknowledgeInputs(frame);
                }

                PredictedFrameID = Mathf.Max(previousPredictedFrameID, confirmedFrameID);
                TrimHistory(confirmedFrameID);
                return;
            }

            Dictionary<long, UnitSnapshot> snapshot = null;
            bool hasPredictionToRewind = firstFrameID <= previousPredictedFrameID &&
                                         _snapshots.TryGetValue(firstFrameID, out snapshot);

            if (hasPredictionToRewind)
            {
                RestoreSnapshot(snapshot, units);
            }

            foreach (var frame in frames)
            {
                if (frame == null || frame.FrameID <= confirmedFrameID) continue;
                if (frame.FrameID != confirmedFrameID + 1) break;

                RemoveFrameHistory(frame.FrameID);
                ApplyAuthoritativeCommands(frame, units);
                SimulateUnits(units);
                confirmedFrameID = frame.FrameID;
                _confirmedFrameID = confirmedFrameID;

                AcknowledgeInputs(frame);
            }

            // Inputs not yet acknowledged cannot stay attached to a frame that is now confirmed.
            foreach (var input in _unconfirmedInputs.Values)
            {
                if (input.PredictedFrameID <= confirmedFrameID)
                {
                    RemovePredictedInput(input.Sequence);
                    input.PredictedFrameID = confirmedFrameID + 1;
                    AddPredictedInput(input);
                }
            }

            PredictedFrameID = confirmedFrameID;
            int replayThrough = Mathf.Max(previousPredictedFrameID, confirmedFrameID);
            for (int frameID = confirmedFrameID + 1; frameID <= replayThrough; frameID++)
            {
                SimulatePredictedFrame(frameID, units);
                PredictedFrameID = frameID;
            }

            TrimHistory(confirmedFrameID);
        }

        private bool FrameMatchesPrediction(OneFrameAllUnitCommands frame)
        {
            var predicted = new List<InputRecord>();
            if (_predictedInputsByFrame.TryGetValue(frame.FrameID, out var inputs))
            {
                foreach (var input in inputs)
                {
                    if (_unconfirmedInputs.ContainsKey(input.Sequence)) predicted.Add(input);
                }
            }

            if (predicted.Count != frame.Commands.Count) return false;
            for (int i = 0; i < predicted.Count; i++)
            {
                var expected = predicted[i];
                var actual = frame.Commands[i];
                if (actual.InputSequence != expected.Sequence || actual.UnitId != expected.UnitId ||
                    actual.CommandType != expected.CommandType || actual.X != expected.X ||
                    actual.Y != expected.Y || actual.Z != expected.Z)
                {
                    return false;
                }
            }
            return true;
        }

        private void AcknowledgeInputs(OneFrameAllUnitCommands frame)
        {
            foreach (var command in frame.Commands)
            {
                if (command.InputSequence <= 0) continue;
                if (_unconfirmedInputs.TryGetValue(command.InputSequence, out var input) &&
                    input.UnitId == command.UnitId)
                {
                    _unconfirmedInputs.Remove(command.InputSequence);
                    RemovePredictedInput(command.InputSequence);
                }
            }
        }

        /// <summary>
        /// 将预测帧逻辑实现出来，先保留当前快照，驱动客户端的逻辑位置，修剪历史
        /// </summary>
        /// <param name="frameID"></param>
        /// <param name="units"></param>
        private void SimulatePredictedFrame(int frameID, Unit[] units)
        {
            CaptureSnapshot(frameID, units);
            if (_predictedInputsByFrame.TryGetValue(frameID, out var inputs))
            {
                foreach (var input in inputs)
                {
                    if (!_unconfirmedInputs.ContainsKey(input.Sequence)) continue;
                    Unit unit = FindUnit(units, input.UnitId);
                    unit?.GetComponent<ClientMoveLogicComponent>()?.ApplyCommand(
                        input.CommandType, input.X, input.Y, input.Z);
                }
            }
            SimulateUnits(units);
            TrimHistory(_confirmedFrameID);
        }

        /// <summary>
        /// 将当前所有客户端状态保留一个快照
        /// </summary>
        /// <param name="frameID"></param>
        /// <param name="units"></param>
        private void CaptureSnapshot(int frameID, Unit[] units)
        {
            var snapshot = new Dictionary<long, UnitSnapshot>();
            foreach (var unit in units)
            {
                var logic = unit?.GetComponent<ClientMoveLogicComponent>();
                if (unit == null || logic == null) continue;
                snapshot[unit.UnitId] = new UnitSnapshot
                {
                    LogicPosition = logic.LogicPosition,
                    TargetPosition = logic.TargetPosition,
                    HasTarget = logic.HasTarget,
                    Speed = logic.Speed
                };
            }
            _snapshots[frameID] = snapshot;
        }

        private static void RestoreSnapshot(Dictionary<long, UnitSnapshot> snapshot, Unit[] units)
        {
            foreach (var unit in units)
            {
                if (unit == null || !snapshot.TryGetValue(unit.UnitId, out var state)) continue;
                var logic = unit.GetComponent<ClientMoveLogicComponent>();
                if (logic == null) continue;
                logic.LogicPosition = state.LogicPosition;
                logic.TargetPosition = state.TargetPosition;
                logic.HasTarget = state.HasTarget;
                logic.Speed = state.Speed;
            }
        }

        private static void ApplyAuthoritativeCommands(OneFrameAllUnitCommands frame, Unit[] units)
        {
            foreach (var command in frame.Commands)
            {
                Unit unit = FindUnit(units, command.UnitId);
                unit?.GetComponent<ClientMoveLogicComponent>()?.ApplyCommand(command);
            }
        }

        private static void SimulateUnits(Unit[] units)
        {
            foreach (var unit in units)
            {
                unit?.GetComponent<ClientMoveLogicComponent>()?.SimulateFrame(FSManagerComment.LogicDeltaTime);
            }
        }

        private void AddPredictedInput(InputRecord input)
        {
            if (!_predictedInputsByFrame.TryGetValue(input.PredictedFrameID, out var inputs))
            {
                inputs = new List<InputRecord>();
                _predictedInputsByFrame.Add(input.PredictedFrameID, inputs);
            }
            if (!inputs.Exists(item => item.Sequence == input.Sequence)) inputs.Add(input);
        }

        private void RemovePredictedInput(long sequence)
        {
            foreach (var pair in _predictedInputsByFrame)
            {
                pair.Value.RemoveAll(input => input.Sequence == sequence);
            }
        }

        private void RemoveFrameHistory(int frameID)
        {
            _snapshots.Remove(frameID);
            _predictedInputsByFrame.Remove(frameID);
        }

        /// <summary>
        /// 修剪历史：将256容量以外的快照删掉 ：删除已经无效的预测输入
        /// </summary>
        /// <param name="confirmedFrameID"></param>
        private void TrimHistory(int confirmedFrameID)
        {
            //将容量以外的快照删掉
            int minimumFrameID = confirmedFrameID - HistoryCapacity;
            foreach (int frameID in new List<int>(_snapshots.Keys))
            {
                if (frameID <= minimumFrameID) _snapshots.Remove(frameID);
            }
            //删除已经无效的预测输入
            foreach (int frameID in new List<int>(_predictedInputsByFrame.Keys))
            {
                if (frameID <= confirmedFrameID && frameID <= minimumFrameID)
                {
                    _predictedInputsByFrame.Remove(frameID);
                }
            }
        }

        private static Unit FindUnit(Unit[] units, long unitId)
        {
            foreach (var unit in units)
            {
                if (unit != null && unit.UnitId == unitId) return unit;
            }
            return null;
        }
    }
}
