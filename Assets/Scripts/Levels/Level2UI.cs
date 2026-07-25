using UnityEngine;

public class Level2UI : MonoBehaviour
{
    public GameObject winPanel;
    bool hasShown = false;

    void OnEnable()
    {
        Level2Controller.OnLevelCompleted += ShowWin;
        InkCoverageLevelController.OnLevelCompleted += ShowWinFromCoverage;
    }

    void OnDisable()
    {
        Level2Controller.OnLevelCompleted -= ShowWin;
        InkCoverageLevelController.OnLevelCompleted -= ShowWinFromCoverage;
    }

    void ShowWinFromCoverage(int completedLevelID)
    {
        if (completedLevelID != 2) return;

        ShowWin();
    }

    void ShowWin()
    {
        if (hasShown) return;
        hasShown = true;

        winPanel.SetActive(true);
        InputModeManager.SetMode(GameMode.WinScreen);

        LevelManager.CompleteLevel(2);
        Debug.Log("[Level2UI] Level2 completed. Current UnlockedLevel = " + LevelManager.GetCurrentLevelNumber());
    }

    public void BackToLobby()
    {
        winPanel.SetActive(false);
        InputModeManager.SetMode(GameMode.Gameplay);

        // 不再 AdvanceLevel，直接切回大厅
        SceneLoader.Instance.SwitchScene("MixAndJam");
    }
}
