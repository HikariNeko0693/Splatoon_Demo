using UnityEngine;
using TMPro;

public class LevelConfirmUI : MonoBehaviour
{
    public static LevelConfirmUI Instance { get; private set; }

    [Header("References")]
    public GameObject visualRoot;
    public TextMeshProUGUI messageText;

    private void Awake()
    {
        // 单例保护（防止重复加载UI Scene）
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        visualRoot.SetActive(false);
    }

    public void Show()
    {
        if (visualRoot == null)
        {
            Debug.LogError("LevelConfirmUI: visualRoot is null");
            return;
        }

        visualRoot.SetActive(true);

        // 进入暂停模式（自动暂停时间 + 锁输入）
        InputModeManager.SetMode(GameMode.Pause);

        UpdateMessage();
    }

    private void UpdateMessage()
    {
        if (LevelManager.IsAllCompleted())
        {
            messageText.text =
                "All levels completed.\nRestart from beginning?";
        }
        else
        {
            int level = LevelManager.GetCurrentLevelNumber();
            messageText.text = $"Enter Level {level}?";
        }
    }

    public void OnYes()
    {
        Close();

        if (LevelManager.IsAllCompleted())
        {
            LevelManager.ResetProgress();
        }

        LevelManager.LoadCurrentLevel();
    }

    public void OnNo()
    {
        Close();
    }

    private void Close()
    {
        // 恢复 Gameplay 模式（自动恢复时间 + 恢复输入）
        InputModeManager.SetMode(GameMode.Gameplay);

        visualRoot.SetActive(false);
    }
}
