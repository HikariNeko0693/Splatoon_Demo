using UnityEngine;

public class Level2UI : MonoBehaviour
{
    public GameObject winPanel;

    bool hasShown = false;

    void OnEnable()
    {
        Level2Controller.OnLevelCompleted += ShowWin;
    }

    void OnDisable()
    {
        Level2Controller.OnLevelCompleted -= ShowWin;
    }

    void ShowWin()
    {
        if (hasShown) return;
        hasShown = true;

        winPanel.SetActive(true);

        InputModeManager.SetMode(GameMode.WinScreen);
    }

    public void BackToLobby()
    {
        winPanel.SetActive(false);

        // 恢复 Gameplay 模式
        InputModeManager.SetMode(GameMode.Gameplay);

        LevelManager.AdvanceLevel();

        SceneLoader.Instance.SwitchScene("MixAndJam");
    }
}
