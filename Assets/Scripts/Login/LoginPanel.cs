using UnityEngine;
using UnityEngine.UI;

/// <summary>Login form. The panel stays visible until the server confirms joining the match.</summary>
public class LoginPanel : MonoBehaviour
{
    public static string PlayerName = string.Empty;

    [Header("场景里拖进来的引用")]
    public InputField nameInput;
    public Button startButton;
    public NetworkManager network;
    public Text tip;

    private void Awake()
    {
        if (startButton != null) startButton.onClick.AddListener(EnterGame);
        if (nameInput != null) nameInput.onEndEdit.AddListener(OnNameEndEdit);
    }

    public void OnNameEndEdit(string value)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) EnterGame();
    }

    public void EnterGame()
    {
        if (nameInput == null)
        {
            if (tip != null) tip.text = "登录输入框未配置";
            return;
        }

        string name = nameInput.text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            if (tip != null) tip.text = "名字不能为空";
            return;
        }

        PlayerName = name;
        if (network == null) network = FindObjectOfType<NetworkManager>();
        if (network == null)
        {
            if (tip != null) tip.text = "找不到 NetworkManager";
            return;
        }

        if (tip != null) tip.text = "正在连接服务器…";
        network.EnterMatch(name);
    }

    public void ShowStatus(string message)
    {
        if (tip != null) tip.text = message;
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}
