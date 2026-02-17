using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 负责在进入 hub 场景时加载 UI 场景（只加载一次），并在 UI 加载后将 UI 根对象设为 DontDestroyOnLoad（使之常驻）。
/// 挂在 SceneLoader Prefab 或 Bootstrap 的常驻对象上。
/// </summary>
public class SceneWatcher_LoadUI : MonoBehaviour
{
    public List<string> hubSceneNames = new List<string>() { "Hub_Lobby", "Hub_Shop", "Hub_Store" };
    public string uiSceneName = "UI"; // UI 场景名（Build Settings 中的名字）
    public bool unloadUiWhenEnterGame = true;
    public List<string> gameSceneNames = new List<string>() { "Game", "Game_Battle" };

    bool uiLoadedAndPersisted = false;

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 进入 Hub 场景时保证 UI 已加载并常驻
        if (hubSceneNames.Contains(scene.name))
        {
            if (!SceneManager.GetSceneByName(uiSceneName).isLoaded)
            {
                Debug.Log($"SceneWatcher: Loading UI scene '{uiSceneName}' additive.");
                StartCoroutine(LoadUiAndPersist());
            }
            else if (!uiLoadedAndPersisted)
            {
                // UI 场景已加载但可能尚未被持久化（edge case），尝试持久化
                PersistUiRoot();
            }
        }
        else if (unloadUiWhenEnterGame && gameSceneNames.Contains(scene.name))
        {
            // 进入 Game 场景：卸载 UI（可选）
            if (SceneManager.GetSceneByName(uiSceneName).isLoaded)
            {
                Debug.Log("SceneWatcher: Unloading UI because entered game scene.");
                StartCoroutine(UnloadUi());
            }
        }
    }

    IEnumerator LoadUiAndPersist()
    {
        var op = SceneManager.LoadSceneAsync(uiSceneName, LoadSceneMode.Additive);
        while (!op.isDone) yield return null;

        // 等一帧让 UI 场景的 Awake/OnEnable 执行，然后把 UI 根设为 DontDestroyOnLoad
        yield return null;
        PersistUiRoot();
    }

    void PersistUiRoot()
    {
        // 找 UI 场景里的根 Canvas（约定: Canvas 有 tag "UIRoot" 或 名称 "UIRoot"）
        Scene uiScene = SceneManager.GetSceneByName(uiSceneName);
        if (!uiScene.isLoaded) return;

        foreach (GameObject go in uiScene.GetRootGameObjects())
        {
            // 你可以用特定名字或 tag 标识 UI 的根（更可靠）
            if (go.name == "UIRoot" || go.CompareTag("UIRoot"))
            {
                DontDestroyOnLoad(go);
                uiLoadedAndPersisted = true;
                Debug.Log("SceneWatcher: UI root persisted (DontDestroyOnLoad).");
                return;
            }
        }

        // 兜底：若没有名为 UIRoot 的物体，就把整个场景第一个 root 持久化（谨慎）
        var roots = uiScene.GetRootGameObjects();
        if (roots.Length > 0)
        {
            DontDestroyOnLoad(roots[0]);
            uiLoadedAndPersisted = true;
            Debug.LogWarning("SceneWatcher: No 'UIRoot' found — persisted first root of UI scene.");
        }
    }

    IEnumerator UnloadUi()
    {
        var op = SceneManager.UnloadSceneAsync(uiSceneName);
        while (!op.isDone) yield return null;
        uiLoadedAndPersisted = false;
        Debug.Log("SceneWatcher: UI scene unloaded.");
    }
}
