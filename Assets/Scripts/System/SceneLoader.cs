using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    private string currentGameplayScene;

    private const string UISceneName = "UI";

    [SerializeField] private float minLoadingTime = 1.5f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 由 Bootstrap 调用
    public void SetInitialScene(string sceneName)
    {
        currentGameplayScene = sceneName;
        Debug.Log("初始 GameplayScene = " + currentGameplayScene);
    }

    public void SwitchScene(string sceneName)
    {
        if (sceneName == currentGameplayScene)
        {
            Debug.Log("已在目标场景，无需切换: " + sceneName);
            return;
        }

        StartCoroutine(SwitchRoutine(sceneName));
    }
    /*
    IEnumerator SwitchRoutine(string sceneName)
    {
        string oldSceneName = currentGameplayScene;

        // 显示 Loading UI
        LoadingUI.Instance.Show();

        // Fade Out
        yield return LoadingUI.Instance.FadeOut();

        // 开始异步加载（不立即激活）
        AsyncOperation asyncLoad =
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        asyncLoad.allowSceneActivation = false;

        // 进度更新
        while (asyncLoad.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            LoadingUI.Instance.SetProgress(progress);
            yield return null;
        }

        // 确保进度条到 100%
        LoadingUI.Instance.SetProgress(1f);

        // 允许激活
        asyncLoad.allowSceneActivation = true;

        while (!asyncLoad.isDone)
            yield return null;

        yield return null;

        // 设置 Active Scene
        Scene targetScene = SceneManager.GetSceneByName(sceneName);
        SceneManager.SetActiveScene(targetScene);

        // 强制刷新环境（防止光照异常）
        DynamicGI.UpdateEnvironment();

        currentGameplayScene = sceneName;

        // 卸载旧场景
        if (!string.IsNullOrEmpty(oldSceneName)
            && oldSceneName != UISceneName)
        {
            Scene oldScene = SceneManager.GetSceneByName(oldSceneName);

            if (oldScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(oldScene);
        }

        // Fade In
        yield return LoadingUI.Instance.FadeIn();

        // 隐藏 Loading UI
        LoadingUI.Instance.Hide();
    }
    */
    IEnumerator SwitchRoutine(string sceneName)
    {
        Debug.Log("准备切换场景: " + sceneName);
        Debug.Log("当前记录的 GameplayScene = " + currentGameplayScene);

        string oldSceneName = currentGameplayScene;

        // 先加载新场景（Additive）
        Scene targetScene = SceneManager.GetSceneByName(sceneName);

        if (!targetScene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        // 等一帧，确保初始化完成（非常关键）
        yield return null;

        // 设置为 Active Scene
        targetScene = SceneManager.GetSceneByName(sceneName);
        if (targetScene.IsValid())
        {
            SceneManager.SetActiveScene(targetScene);
            Debug.Log("ActiveScene 已切换为: " + targetScene.name);
        }

        currentGameplayScene = sceneName;

        // 再卸载旧 Gameplay 场景（不动 UI）
        if (!string.IsNullOrEmpty(oldSceneName)
            && oldSceneName != UISceneName)
        {
            Scene oldScene = SceneManager.GetSceneByName(oldSceneName);

            if (oldScene.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(oldScene);
            }
        }

        // 关闭 UI
        CanvasController controller = FindObjectOfType<CanvasController>();
        if (controller != null)
        {
            controller.SetUIVisibility(false);
        }
    }
}
