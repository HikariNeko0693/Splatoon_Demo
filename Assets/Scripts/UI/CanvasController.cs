using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

/// <summary>
/// 改进版 CanvasController
/// 要求：UI 场景里将实际需要显示/隐藏的根 UI 挂到 uiRoot（例如 UIRoot/MenuRoot）
/// 并把该脚本所在的 GameObject 也随 UIRoot 被持久化（可在 SceneWatcher_LoadUI 中把 UIRoot 做 DontDestroyOnLoad）。
/// </summary>
public class CanvasController : MonoBehaviour
{
    [Header("Background Pages (按顺序: BG_Map, BG_Player, BG_Settings)")]
    public Image[] backgroundPages;

    [Header("Content Panels (按顺序: Panel_Map, Panel_Player, Panel_Setting)")]
    public GameObject[] contentPanels;

    [Header("Top Buttons Highlights (按顺序: Map, Player, Setting)")]
    public Image[] topHighlights;

    [Header("UI Root (the GameObject to Enable/Disable when toggling UI).")]
    public GameObject uiRoot; // 必填：指向 MenuRoot 或你要开关的子节点（不要把整个持久化物体隐藏）

    [Header("Navigation Settings")]
    public int currentPageIndex = 0;

    [Header("Hub Scenes (允许在这些场景按 M 打开 UI)")]
    public List<string> hubSceneNames = new List<string>() { "MixAndJam", "Hub_Shop", "Hub_Store" };

    [Header("选项")]
    public KeyCode toggleKey = KeyCode.M;
    public KeyCode closeKey = KeyCode.Escape;

    private int totalPages = 0;
    private bool isUIOpen = false;

    public string playerTag = "Player"; // 在 Inspector 填 "Player"，或把其他查找方式改成你的项目
    private Behaviour[] cachedPlayerControllers;


    void Awake()
    {
        // 容错：如果 uiRoot 为空，尽量查找名为 "MenuRoot" 或 "UIRoot" 的对象作为 uiRoot（便于快速测试）
        if (uiRoot == null)
        {
            var maybe = GameObject.Find("MenuRoot") ?? GameObject.Find("UIRoot");
            if (maybe != null) uiRoot = maybe;
        }

        totalPages = (backgroundPages != null) ? backgroundPages.Length : 0;

        // 如果该脚本所在对象需要跨场景，请在外部（SceneWatcher_LoadUI）对 UI 根对象 DontDestroyOnLoad
        // 也可以把脚本所在的对象持久化（取消注释下一行即可）
        // DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        // 初始化 UI 状态：确保 uiRoot 存在再操作
        if (uiRoot != null)
        {
            // 初始时隐藏（如果你希望默认显示则改为 true）
            SetUIVisibility(false, force: true);
        }
        else
        {
            Debug.LogWarning("[CanvasController] uiRoot 未指定（请在 Inspector 绑定）。");
        }

        CachePlayerControllers();
    }

    void Update()
    {
        // 切换键：只在允许的 Hub 场景中生效（避免在 Game 场景误打开）
        if (Input.GetKeyDown(toggleKey))
        {
            string active = SceneManager.GetActiveScene().name;
            // 若 hubSceneNames 为空则允许在任何场景打开（兼容）
            if (hubSceneNames == null || hubSceneNames.Count == 0 || hubSceneNames.Contains(active))
            {
                ToggleUI();
            }
            else
            {
                // 在非 Hub 场景按 M 不做任何事（或你可以允许打开）
                Debug.Log($"[CanvasController] 当前场景 {active} 不允许用 {toggleKey} 打开 UI。");
            }
        }

        // Esc 键关闭（如果 UI 打开）
        if (isUIOpen && Input.GetKeyDown(closeKey))
        {
            SetUIVisibility(false);
        }

        // 导航快捷键（只在 UI 打开时生效）
        if (isUIOpen)
        {
            // 左/右 翻页（你之前用 A/D），保留
            if (Input.GetKeyDown(KeyCode.A))
            {
                SwitchToPage((currentPageIndex - 1 + totalPages) % totalPages);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                SwitchToPage((currentPageIndex + 1) % totalPages);
            }
        }
        Debug.Log("当前 ActiveScene: " + SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// 外部调用：显示（或隐藏）UI
    /// </summary>
    public void ToggleUI()
    {
        SetUIVisibility(!isUIOpen);
    }

    /// <summary>
    /// 外部调用：强制设置 UI 可见性。
    /// force = true 将不执行场景检测或者额外逻辑（用于初始化）
    /// </summary>
    public void SetUIVisibility(bool visible, bool force = false)
    {
        if (uiRoot == null)
        {
            Debug.LogWarning("[CanvasController] uiRoot 未设置，无法切换 UI 可见性。");
            return;
        }

        // 如果不是强制，并且想要限制在特定场景打开，可在此增加逻辑（当前已在 Update 中做判断）
        uiRoot.SetActive(visible);
        isUIOpen = visible;

        if (visible)
        {
            // 显示时确保显示正确页面
            if (totalPages > 0)
                SwitchToPage(currentPageIndex);

            // 解锁鼠标
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // 如果需要，通知其他系统（例如暂停角色输入），这里可以触发事件或设置全局标志
            // GameInputManager.Instance?.SetUiOpen(true); // 示例（如果你有输入管理器）
            SetPlayerControlEnabled(false);
        }
        else
        {
            // 隐藏时收起鼠标
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // 通知外部恢复输入
            // GameInputManager.Instance?.SetUiOpen(false);
            SetPlayerControlEnabled(true);
        }
    }

    // 切换页面（外部按钮也可直接调用）
    public void SwitchToPage(int index)
    {
        if (index < 0 || index >= totalPages) return;
        if (index == currentPageIndex) return;

        for (int i = 0; i < totalPages; i++)
        {
            if (backgroundPages != null && i < backgroundPages.Length && backgroundPages[i] != null)
                backgroundPages[i].gameObject.SetActive(i == index);

            if (contentPanels != null && i < contentPanels.Length && contentPanels[i] != null)
                contentPanels[i].SetActive(i == index);
        }

        UpdateTopNavigation(index);

        currentPageIndex = index;
        Debug.Log("[CanvasController] 切换到页面: " + GetPageName(index));
    }

    private void UpdateTopNavigation(int index)
    {
        if (topHighlights == null) return;
        for (int i = 0; i < topHighlights.Length; i++)
        {
            if (topHighlights[i] != null)
                topHighlights[i].gameObject.SetActive(i == index);
        }
    }

    private string GetPageName(int index)
    {
        switch (index)
        {
            case 0: return "地图";
            case 1: return "玩家";
            case 2: return "设置";
            default: return "未知";
        }
    }

    // UI 地图按钮调用：切换到指定 Hub 场景并关闭 UI（在按钮的 OnClick 里绑定）
    public void OnMapButtonClicked(string hubSceneName)
    {
        if (string.IsNullOrEmpty(hubSceneName))
        {
            Debug.LogWarning("[CanvasController] OnMapButtonClicked 被调用但 hubSceneName 为空。");
            return;
        }

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.SwitchScene(hubSceneName);
        }
        else
        {
            // 兼容：如果没有 SceneLoader，则做普通替换加载（可能会卸载 UI）
            SceneManager.LoadScene(hubSceneName, LoadSceneMode.Single);
        }

        // 切换场景后通常希望关闭菜单
        SetUIVisibility(false);
    }

    // 给按钮用：切换到某一页
    public void OnTopTabClicked(int pageIndex)
    {
        SwitchToPage(pageIndex);
    }

    // 给按钮用：关闭 UI
    public void CloseUI()
    {
        SetUIVisibility(false);
    }

    void CachePlayerControllers()
    {
        var playerGO = GameObject.FindGameObjectWithTag(playerTag);
        if (playerGO == null) return;

        // 把你希望暂时禁用的脚本列出来，比如 PlayerMovement、Movement、MovementInput
        var list = new System.Collections.Generic.List<Behaviour>();
        var pm = playerGO.GetComponent<PlayerMovement>();
        if (pm != null) list.Add(pm);
        var mv = playerGO.GetComponent<Movement>();
        if (mv != null) list.Add(mv);
        var mi = playerGO.GetComponent<MovementInput>();
        if (mi != null) list.Add(mi);

        cachedPlayerControllers = list.ToArray();
    }

    public void SetPlayerControlEnabled(bool enabled)
    {
        if (cachedPlayerControllers == null) CachePlayerControllers();
        if (cachedPlayerControllers == null) return;

        foreach (var c in cachedPlayerControllers)
        {
            if (c == null) continue;
            c.enabled = enabled;
        }
    }
}
