using UnityEngine;

public static class InputModeManager
{
    public static void SetMode(GameMode mode)
    {
        GameState.CurrentMode = mode;

        switch (mode)
        {
            case GameMode.Gameplay:
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;

            case GameMode.UIOverlay:
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameMode.Pause:
            case GameMode.WinScreen:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
        }
    }
}
