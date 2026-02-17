using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;
    private string currentHubScene = null; // 记录当前 hub 场景名（如果由 LoadHubScene 切换）

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void LoadSceneReplace(string sceneName)
    {
        StartCoroutine(LoadReplaceCoroutine(sceneName));
    }

    IEnumerator LoadReplaceCoroutine(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) yield break;
        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        while (!op.isDone) yield return null;
    }

    public void LoadSceneAdditive(string sceneName)
    {
        StartCoroutine(LoadAdditiveCoroutine(sceneName));
    }

    IEnumerator LoadAdditiveCoroutine(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) yield break;
        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        while (!op.isDone) yield return null;
    }

    public void LoadHubScene(string hubSceneName)
    {
        StartCoroutine(LoadHubCoroutine(hubSceneName));
    }

    IEnumerator LoadHubCoroutine(string hubSceneName)
    {
        if (string.IsNullOrEmpty(hubSceneName)) yield break;

        // 如果 UI 场景已加载（常驻），我们用 Additive 加载新 Hub，再卸载旧 Hub，这样 UI 不被卸载
        bool uiLoaded = SceneManager.GetSceneByName("UI").isLoaded;

        if (uiLoaded)
        {
            // 加载目标 hub（additive）
            var op = SceneManager.LoadSceneAsync(hubSceneName, LoadSceneMode.Additive);
            while (!op.isDone) yield return null;

            // 设置新场景为 active
            var newScene = SceneManager.GetSceneByName(hubSceneName);
            if (newScene.IsValid())
                SceneManager.SetActiveScene(newScene);

            // 卸载旧 hub（如果有且不是 UI）
            if (!string.IsNullOrEmpty(currentHubScene) && SceneManager.GetSceneByName(currentHubScene).isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(currentHubScene);
            }

            currentHubScene = hubSceneName;
        }
        else
        {
            // UI 未加载（初次进入），直接替换加载（Simple）
            var op = SceneManager.LoadSceneAsync(hubSceneName, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            currentHubScene = hubSceneName;
        }
    }
}
