using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    public string uiSceneName = "UI";
    public string firstSceneName = "MixAndJam";

    IEnumerator Start()
    {
        // 加载 UI
        yield return SceneManager.LoadSceneAsync(uiSceneName, LoadSceneMode.Additive);

        // 加载大厅
        yield return SceneManager.LoadSceneAsync(firstSceneName, LoadSceneMode.Additive);

        Scene loadedScene = SceneManager.GetSceneByName(firstSceneName);
        SceneManager.SetActiveScene(loadedScene);

        SceneLoader.Instance.SetInitialScene(firstSceneName);

        // 不销毁整个 Bootstrap.scene
        // 只销毁 Loader 脚本
        Destroy(this);
    }
}
