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

        GameState.IsInputLocked = true;   // 锁输入
        Time.timeScale = 0f;      // 暂停游戏

        winPanel.SetActive(true); // 直接显示UI
    }

    public void NextLevel()
    {
        GameState.IsInputLocked = false;    //解锁
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void BackToLobby()
    {
        GameState.IsInputLocked = false;    //解锁
        Time.timeScale = 1f;
        SceneManager.LoadScene("MixAndJam");    // 即Lobby，这里保留了原项目的场景名
    }
}
