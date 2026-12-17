using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ns
{
    /// <summary>Connects serialized scene UI controls to local recording and playback.</summary>
    public sealed class ReplayMenuController : MonoBehaviour
    {
        [Header("Scene UI references")]
        public Button viewReplayButton;
        public Button leaveMatchButton;
        public Button closeReplayListButton;
        public Button exitPlaybackButton;
        public GameObject replayListPanel;
        public RectTransform replayListContent;
        public GameObject emptyStateText;
        public ReplayListItem replayItemPrefab;
        public Text statusText;

        private LoginPanel _loginPanel;
        private NetworkManager _network;
        private ReplayManager _replayManager;
        private bool _playbackWasOpened;

        private void Awake()
        {
            _loginPanel = FindObjectOfType<LoginPanel>();
            _network = FindObjectOfType<NetworkManager>();
            _replayManager = GetComponent<ReplayManager>();

            if (viewReplayButton != null) viewReplayButton.onClick.AddListener(OpenReplayList);
            if (leaveMatchButton != null) leaveMatchButton.onClick.AddListener(() => _network?.LeaveMatch());
            if (closeReplayListButton != null) closeReplayListButton.onClick.AddListener(CloseReplayList);
            if (exitPlaybackButton != null) exitPlaybackButton.onClick.AddListener(StopPlayback);

            if (_replayManager != null)
            {
                _replayManager.PlaybackStarted += OnPlaybackStarted;
                _replayManager.PlaybackFinished += OnPlaybackFinished;
            }

            if (replayListPanel != null) replayListPanel.SetActive(false);
            if (emptyStateText != null) emptyStateText.SetActive(false);
            if (leaveMatchButton != null) leaveMatchButton.gameObject.SetActive(false);
            if (exitPlaybackButton != null) exitPlaybackButton.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_replayManager == null) return;
            _replayManager.PlaybackStarted -= OnPlaybackStarted;
            _replayManager.PlaybackFinished -= OnPlaybackFinished;
        }

        public void OnMatchStarted()
        {
            _loginPanel?.SetVisible(false);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(false);
            if (leaveMatchButton != null) leaveMatchButton.gameObject.SetActive(true);
            SetStatus("已加入对局");
        }

        public void OnReturnedToMenu()
        {
            _loginPanel?.SetVisible(true);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(true);
            if (leaveMatchButton != null) leaveMatchButton.gameObject.SetActive(false);
            if (exitPlaybackButton != null) exitPlaybackButton.gameObject.SetActive(false);
            string savedPath = _replayManager != null ? _replayManager.LastSavedPath : null;
            SetStatus(savedPath == null ? "已返回主界面" : $"回放已保存：{Path.GetFileName(savedPath)}");
            _loginPanel?.ShowStatus(string.Empty);
        }

        private void OpenReplayList()
        {
            if (_replayManager == null || replayListPanel == null || replayListContent == null || replayItemPrefab == null)
            {
                SetStatus("回放 UI 预制件引用未配置");
                return;
            }

            ClearReplayEntries();
            string[] files = _replayManager.GetReplayFiles();
            if (files.Length == 0)
            {
                if (emptyStateText != null) emptyStateText.SetActive(true);
                SetStatus(string.Empty);
            }
            else
            {
                if (emptyStateText != null) emptyStateText.SetActive(false);
                SetStatus(string.Empty);
                for (int i = 0; i < files.Length; i++)
                {
                    string path = files[i];
                    ReplayListItem item = Instantiate(replayItemPrefab, replayListContent, false);
                    RectTransform rect = item.GetComponent<RectTransform>();
                    rect.anchorMin = new Vector2(0, 1);
                    rect.anchorMax = new Vector2(1, 1);
                    rect.pivot = new Vector2(0.5f, 1);
                    rect.sizeDelta = new Vector2(-24, 50);
                    rect.anchoredPosition = new Vector2(0, -i * 58);
                    item.Setup(Path.GetFileNameWithoutExtension(path), () => StartPlayback(path));
                }
            }

            replayListContent.sizeDelta = new Vector2(replayListContent.sizeDelta.x, Mathf.Max(1, files.Length) * 58);

            replayListPanel.SetActive(true);
        }

        private void StartPlayback(string path)
        {
            if (_replayManager == null || !_replayManager.StartPlayback(path)) return;
            _playbackWasOpened = true;
            replayListPanel.SetActive(false);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(false);
            _loginPanel?.SetVisible(false);
            SetStatus("正在播放回放");
        }

        private void OnPlaybackStarted()
        {
            if (exitPlaybackButton != null) exitPlaybackButton.gameObject.SetActive(true);
        }

        private void OnPlaybackFinished()
        {
            if (!_playbackWasOpened) return;
            _playbackWasOpened = false;
            if (exitPlaybackButton != null) exitPlaybackButton.gameObject.SetActive(false);
            _loginPanel?.SetVisible(true);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(true);
            SetStatus("回放播放完成");
        }

        private void StopPlayback()
        {
            if (_replayManager != null) _replayManager.StopPlayback();
            _playbackWasOpened = false;
            if (exitPlaybackButton != null) exitPlaybackButton.gameObject.SetActive(false);
            _loginPanel?.SetVisible(true);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(true);
            SetStatus("已退出回放");
        }

        private void CloseReplayList()
        {
            if (replayListPanel != null) replayListPanel.SetActive(false);
            if (viewReplayButton != null) viewReplayButton.gameObject.SetActive(true);
        }

        private void ClearReplayEntries()
        {
            for (int i = replayListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(replayListContent.GetChild(i).gameObject);
            }
        }

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}
