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
        // 进入胜利模式（自动暂停时间 + 锁输入）
        InputModeManager.SetMode(GameMode.WinScreen);
    }

    public void NextLevel()
    {
        winPanel.SetActive(false);

        // 恢复 Gameplay 模式
        InputModeManager.SetMode(GameMode.Gameplay);

        LevelManager.AdvanceLevel();

        if (LevelManager.IsAllCompleted())
            SceneLoader.Instance.SwitchScene("MixAndJam");
        else
            LevelManager.LoadCurrentLevel();
    }

    public void BackToLobby()
    {
        // 恢复正常模式
        InputModeManager.SetMode(GameMode.Gameplay);

        SceneLoader.Instance.SwitchScene("MixAndJam");
    }

    public void DebugClickTest()
    {
        Debug.Log("BUTTON CLICKED");
    }
}
