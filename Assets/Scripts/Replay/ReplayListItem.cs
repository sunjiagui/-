using System;
using UnityEngine;
using UnityEngine.UI;

namespace ns
{
    /// <summary>Visual row prefab used for each JSON file in the replay picker.</summary>
    public sealed class ReplayListItem : MonoBehaviour
    {
        public Button button;
        public Text label;

        public void Setup(string title, Action onClick)
        {
            if (label != null) label.text = title;
            if (button == null) button = GetComponent<Button>();
            if (button == null) return;

            button.onClick.RemoveAllListeners();
            if (onClick != null) button.onClick.AddListener(() => onClick());
        }
    }
}
