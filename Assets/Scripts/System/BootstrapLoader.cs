using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    [Header("Scenes (exact names must match Build Settings)")]
    public string uiSceneName = "UI";           // UI 场景名（Additive 加载）
    public string firstHubScene = "Hub_Lobby"; // 第一个要打开的 Hub 场景（替换加载）

    [Header("Optional Singletons (if you have prefabs)")]
    public GameObject settingsManagerPrefab;    // 可选：SettingsManager Prefab（若你做成 prefab）
    public GameObject cameraServicePrefab;     // 可选：CameraService Prefab（若做成 prefab）
    public GameObject sceneLoaderPrefab;       // 可选：SceneLoader Prefab

    IEnumerator Start()
    {
        // 如果你有把 Managers 做成 Prefab，可以在这里实例化（并设置 DontDestroyOnLoad 在对应脚本内）
        if (settingsManagerPrefab != null)
            Instantiate(settingsManagerPrefab);

        if (cameraServicePrefab != null)
            Instantiate(cameraServicePrefab);

        if (sceneLoaderPrefab != null)
            Instantiate(sceneLoaderPrefab);

        // 1) 加载 UI 场景（Additive）
        if (!string.IsNullOrEmpty(uiSceneName))
        {
            var op = SceneManager.LoadSceneAsync(uiSceneName, LoadSceneMode.Additive);
            while (!op.isDone)
                yield return null;
            Debug.Log($"Bootstrap: UI scene '{uiSceneName}' loaded (additive).");
        }

        // 等一帧确保 UI 的 Awake/OnEnable 执行
        yield return null;

        // 2) 加载第一个 Hub 场景（Replace current bootstrap）
        if (!string.IsNullOrEmpty(firstHubScene))
        {
            var op2 = SceneManager.LoadSceneAsync(firstHubScene, LoadSceneMode.Single); // 替换当前场景
            while (!op2.isDone)
                yield return null;
            Debug.Log($"Bootstrap: First hub scene '{firstHubScene}' loaded.");
        }
    }
}
