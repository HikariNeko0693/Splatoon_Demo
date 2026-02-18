using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    private string currentGameplayScene;

    private const string UISceneName = "UI";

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

    IEnumerator SwitchRoutine(string sceneName)
    {
        Debug.Log("准备切换场景: " + sceneName);
        Debug.Log("当前记录的 GameplayScene = " + currentGameplayScene);

        // 永远不卸载 UI
        if (!string.IsNullOrEmpty(currentGameplayScene)
            && currentGameplayScene != UISceneName)
        {
            Scene oldScene = SceneManager.GetSceneByName(currentGameplayScene);

            if (oldScene.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(oldScene);
            }
        }

        // 如果目标场景还没加载，才加载
        Scene targetScene = SceneManager.GetSceneByName(sceneName);
        if (!targetScene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        // 设置 ActiveScene
        targetScene = SceneManager.GetSceneByName(sceneName);
        if (targetScene.IsValid())
        {
            SceneManager.SetActiveScene(targetScene);
            Debug.Log("ActiveScene 已切换为: " + targetScene.name);
        }

        currentGameplayScene = sceneName;

        // 切场景后强制关闭 UI
        CanvasController controller = FindObjectOfType<CanvasController>();
        if (controller != null)
        {
            controller.SetUIVisibility(false);
        }
    }
}