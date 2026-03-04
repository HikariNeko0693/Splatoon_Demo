using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1UI : MonoBehaviour
{
    public GameObject winPanel;   // 整个UI根节点

    bool hasShown = false;

    void OnEnable()
    {
        Level1Controller.OnLevelCompleted += ShowWin;
    }

    void OnDisable()
    {
        Level1Controller.OnLevelCompleted -= ShowWin;
    }

    void ShowWin()
    {
        if (hasShown) return;
        hasShown = true;

        winPanel.SetActive(true);
        InputModeManager.SetMode(GameMode.WinScreen);

        // 只有在通关普通关卡时才 AdvanceLevel
        if (!LevelManager.IsAllCompleted())
        {
            LevelManager.AdvanceLevel();
            Debug.Log("[Level1UI] Advanced to next level. Current UnlockedLevel = " + LevelManager.GetCurrentLevelNumber());
        }
        else
        {
            Debug.Log("[Level1UI] Last level completed. UnlockedLevel = " + LevelManager.GetCurrentLevelNumber());
        }
    }

    public void NextLevel()
    {
        winPanel.SetActive(false);
        InputModeManager.SetMode(GameMode.Gameplay);

        // 跳过 AdvanceLevel，因为 ShowWin 已经处理
        if (LevelManager.IsAllCompleted())
        {
            SceneLoader.Instance.SwitchScene("MixAndJam");
        }
        else
        {
            LevelManager.LoadCurrentLevel();
        }
    }

    public void BackToLobby()
    {
        winPanel.SetActive(false);
        InputModeManager.SetMode(GameMode.Gameplay);

        // 不再 AdvanceLevel 或修改存档
        SceneLoader.Instance.SwitchScene("MixAndJam");
    }

    public void DebugClickTest()
    {
        Debug.Log("BUTTON CLICKED");
    }
}
