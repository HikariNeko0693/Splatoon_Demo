using UnityEngine;

public enum GameMode
{
    Gameplay,   // 正常游戏中
    UIOverlay,  // 打开UI但不暂停（例如地图）
    Pause,      // 暂停菜单
    WinScreen   // 通关结算
}

public static class GameState
{
    public static GameMode CurrentMode = GameMode.Gameplay;

    public static bool IsPlayerControlEnabled =>
        CurrentMode == GameMode.Gameplay;

    public static bool IsTimePaused =>
        CurrentMode == GameMode.Pause ||
        CurrentMode == GameMode.WinScreen;
}
