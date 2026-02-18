using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    public string uiSceneName = "UI";
    public string firstSceneName = "MixAndJam";     // 大厅

    IEnumerator Start()
    {
        yield return SceneManager.LoadSceneAsync("UI", LoadSceneMode.Additive);

        var asyncLoad = SceneManager.LoadSceneAsync(firstSceneName, LoadSceneMode.Additive);
        yield return asyncLoad;

        Debug.Log("当前 ActiveScene 是: " + SceneManager.GetActiveScene().name);

        Scene loadedScene = SceneManager.GetSceneByName(firstSceneName);
        SceneManager.SetActiveScene(loadedScene);

        Debug.Log("切换后 ActiveScene 是: " + SceneManager.GetActiveScene().name);

        SceneLoader.Instance.SetInitialScene(firstSceneName);

        Destroy(gameObject);
    }
}