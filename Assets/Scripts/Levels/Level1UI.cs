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
    }

    public void NextLevel()
    {
        winPanel.SetActive(false);

        InputModeManager.SetMode(GameMode.Gameplay);

        LevelManager.AdvanceLevel();

        if (LevelManager.IsAllCompleted())
            SceneManager.LoadScene("MixAndJam");
        else
            LevelManager.LoadCurrentLevel();
    }

    public void BackToLobby()
    {
        GameState.IsInputLocked = false;    //解锁
        Time.timeScale = 1f;
        SceneManager.LoadScene("MixAndJam");    // 即Lobby，这里保留了原项目的场景名
    }
}
