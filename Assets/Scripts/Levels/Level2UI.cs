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

        Debug.Log("[Level2UI] Level2 completed. Current UnlockedLevel = " + LevelManager.GetCurrentLevelNumber());

        LevelManager.ResetProgress(); // 保存后 UnlockedLevel = 1
    }

    public void BackToLobby()
    {
        winPanel.SetActive(false);
        InputModeManager.SetMode(GameMode.Gameplay);

        // 不再 AdvanceLevel，直接切回大厅
        SceneLoader.Instance.SwitchScene("MixAndJam");
    }
}
