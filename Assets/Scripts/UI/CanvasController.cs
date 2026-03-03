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

    public string playerTag = "Player";

    public Cinemachine.CinemachineFreeLook freeLookCamera;

    void Awake()
    {

        if (uiRoot == null)
        {
            var maybe = GameObject.Find("MenuRoot") ?? GameObject.Find("UIRoot");
            if (maybe != null) uiRoot = maybe;
        }

        totalPages = (backgroundPages != null) ? backgroundPages.Length : 0;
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
                Debug.Log("D");
                SwitchToPage((currentPageIndex - 1 + totalPages) % totalPages);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                SwitchToPage((currentPageIndex + 1) % totalPages);
            }
        }
        // Debug.Log("当前 ActiveScene: " + SceneManager.GetActiveScene().name);
        if (Input.GetMouseButtonDown(0))
        {
            var pointerData = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
            pointerData.position = Input.mousePosition;

            var results = new List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerData, results);

            Debug.Log("UI Hit Count: " + results.Count);

            foreach (var r in results)
            {
                Debug.Log("Hit: " + r.gameObject.name);
            }
        }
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
    /*
    public void SetUIVisibility(bool visible, bool force = false)
    {
        if (uiRoot == null)
        {
            Debug.LogWarning("[CanvasController] uiRoot 未设置，无法切换 UI 可见性。");
            return;
        }

        uiRoot.SetActive(visible);
        isUIOpen = visible;

        // 统一输入锁
        GameState.IsInputLocked = visible;
        SetCameraAxisEnabled(!visible);

        // 打开 UI 时不要直接控制鼠标, 关闭 UI 时必须锁回鼠标
        if (visible)
        {
            if (totalPages > 0)
                SwitchToPage(currentPageIndex);;
        }
        else
        {
            FindObjectOfType<PlayerPageController>()?.CommitSelection();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    */
    public void SetUIVisibility(bool visible, bool force = false)
    {
        if (uiRoot == null)
        {
            Debug.LogWarning("[CanvasController] uiRoot 未设置，无法切换 UI 可见性。");
            return;
        }

        uiRoot.SetActive(visible);
        isUIOpen = visible;

        if (visible)
        {
            // 进入 UIOverlay 模式
            InputModeManager.SetMode(GameMode.UIOverlay);

            if (totalPages > 0)
                SwitchToPage(currentPageIndex);
        }
        else
        {
            // 返回 Gameplay 模式
            InputModeManager.SetMode(GameMode.Gameplay);

            FindObjectOfType<PlayerPageController>()?.CommitSelection();
        }
    }

    // 切换页面（外部按钮也可直接调用）
    public void SwitchToPage(int index)
    {
        if (index < 0 || index >= totalPages) return;

        for (int i = 0; i < totalPages; i++)
        {
            if (backgroundPages != null && i < backgroundPages.Length && backgroundPages[i] != null)
                backgroundPages[i].gameObject.SetActive(i == index);

            if (contentPanels != null && i < contentPanels.Length && contentPanels[i] != null)
                contentPanels[i].SetActive(i == index);
        }

        UpdateTopNavigation(index);

        currentPageIndex = index;

        UpdateCursorModeForPage(index);

        Debug.Log("[CanvasController] 切换到页面: " + GetPageName(index));
        Debug.Log("Switch Page: " + index +
          " | LockState: " + GameState.IsInputLocked);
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

    // 仅player页和setting页需要鼠标
    void UpdateCursorModeForPage(int index)
    {
        if (!isUIOpen)
            return;

        // 0 = Map
        if (index == 0)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else // 1 = Player, 2 = Setting
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    /*
    void SetCameraAxisEnabled(bool enabled)
    {
        if (freeLookCamera == null) return;

        if (enabled)
        {
            freeLookCamera.m_XAxis.m_InputAxisName = "Mouse X";
            freeLookCamera.m_YAxis.m_InputAxisName = "Mouse Y";
            freeLookCamera.m_XAxis.m_MaxSpeed = 300;
            freeLookCamera.m_YAxis.m_MaxSpeed = 2;
        }
        else
        {
            freeLookCamera.m_XAxis.m_InputAxisName = "";
            freeLookCamera.m_YAxis.m_InputAxisName = "";
            freeLookCamera.m_XAxis.m_MaxSpeed = 0;
            freeLookCamera.m_YAxis.m_MaxSpeed = 0;
        }
    }
    */
}
