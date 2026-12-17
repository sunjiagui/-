using ns;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Editor-only asset authoring menu for the replay UI prefab and SampleScene instance.</summary>
public static class ReplayMenuAssetBuilder
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string ReplayItemPath = PrefabFolder + "/ReplayListItem.prefab";
    private const string ReplayMenuPath = PrefabFolder + "/ReplayMenu.prefab";
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Frame Sync/Create Replay UI Prefabs and Scene Instance")]
    public static void BuildAndPlace()
    {
        if (!AssetDatabase.IsValidFolder(PrefabFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        ReplayListItem rowPrefab = BuildReplayItemPrefab();
        GameObject menuPrefab = BuildReplayMenuPrefab(rowPrefab);

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject oldSceneObject = GameObject.Find("ReplayMenuCanvas");
        if (oldSceneObject != null) Object.DestroyImmediate(oldSceneObject);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(menuPrefab);
        instance.name = "ReplayMenuCanvas";

        EnsureEventSystem();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"Replay UI assets created and placed in SampleScene: {ReplayMenuPath}");
    }

    private static ReplayListItem BuildReplayItemPrefab()
    {
        GameObject row = CreateButtonObject("ReplayListItem", null, Vector2.zero, new Vector2(560, 50), new Color(0.16f, 0.21f, 0.29f, 1));
        ReplayListItem item = row.AddComponent<ReplayListItem>();
        item.button = row.GetComponent<Button>();
        item.label = CreateText("Replay", row.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-28, 0), 20, TextAnchor.MiddleLeft);
        ReplayListItem prefab = PrefabUtility.SaveAsPrefabAsset(row, ReplayItemPath).GetComponent<ReplayListItem>();
        Object.DestroyImmediate(row);
        return prefab;
    }

    private static GameObject BuildReplayMenuPrefab(ReplayListItem rowPrefab)
    {
        GameObject root = new GameObject("ReplayMenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.layer = 5;

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        ReplayManager replayManager = root.AddComponent<ReplayManager>();
        ReplayMenuController controller = root.AddComponent<ReplayMenuController>();

        Button viewReplay = CreateButton("查看回放", root.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 235), new Vector2(270, 58), new Color(0.12f, 0.42f, 0.72f, 1));
        Button leaveMatch = CreateButton("离开对局", root.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-125, -55), new Vector2(200, 50), new Color(0.60f, 0.20f, 0.18f, 1));
        leaveMatch.gameObject.SetActive(false);
        Button exitPlayback = CreateButton("退出回放", root.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-125, -55), new Vector2(200, 50), new Color(0.24f, 0.32f, 0.43f, 1));
        exitPlayback.gameObject.SetActive(false);
        Text status = CreateText("", root.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 190), new Vector2(900, 36), 18, TextAnchor.MiddleCenter);

        GameObject panel = CreatePanel("ReplayListPanel", root.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 720), new Color(0.06f, 0.075f, 0.10f, 0.98f));
        Text title = CreateText("本地回放", panel.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(560, 56), 30, TextAnchor.MiddleCenter);
        Button close = CreateButton("返回", panel.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-70, -42), new Vector2(100, 42), new Color(0.23f, 0.29f, 0.37f, 1));

        GameObject viewport = new GameObject("ReplayListViewport", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
        viewport.layer = 5;
        viewport.transform.SetParent(panel.transform, false);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        SetRect(viewportRect, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        viewportRect.offsetMin = new Vector2(32, 34);
        viewportRect.offsetMax = new Vector2(-32, -108);
        Image viewportImage = viewport.GetComponent<Image>();
        viewportImage.color = new Color(1, 1, 1, 0.035f);
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject contentObject = new GameObject("ReplayListContent", typeof(RectTransform));
        contentObject.layer = 5;
        contentObject.transform.SetParent(viewport.transform, false);
        RectTransform content = contentObject.GetComponent<RectTransform>();
        SetRect(content, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 0));
        ScrollRect scroll = viewport.GetComponent<ScrollRect>();
        scroll.content = content;
        scroll.viewport = viewportRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30;

        GameObject emptyState = CreateText("还没有本地回放", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 52), 22, TextAnchor.MiddleCenter).gameObject;
        emptyState.SetActive(false);

        controller.viewReplayButton = viewReplay;
        controller.leaveMatchButton = leaveMatch;
        controller.closeReplayListButton = close;
        controller.exitPlaybackButton = exitPlayback;
        controller.replayListPanel = panel;
        controller.replayListContent = content;
        controller.emptyStateText = emptyState;
        controller.replayItemPrefab = rowPrefab;
        controller.statusText = status;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, ReplayMenuPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Undo.RegisterCreatedObjectUndo(eventSystem, "Create replay UI EventSystem");
    }

    private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.layer = 5;
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), position, size);
        panel.GetComponent<Image>().color = color;
        return panel;
    }

    private static Button CreateButton(string title, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color color)
    {
        GameObject buttonObject = CreateButtonObject(title, parent, position, size, color);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), position, size);
        Text label = CreateText(title, buttonObject.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 20, TextAnchor.MiddleCenter);
        label.fontStyle = FontStyle.Bold;
        return buttonObject.GetComponent<Button>();
    }

    private static GameObject CreateButtonObject(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.layer = 5;
        if (parent != null) buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        if (parent != null) SetRect(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);
        Image image = buttonObject.GetComponent<Image>();
        image.color = color;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        return buttonObject;
    }

    private static Text CreateText(string value, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.layer = 5;
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), position, size);
        Text text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }
}
