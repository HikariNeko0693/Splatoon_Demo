using System;

public static class Level2Controller
{
    public static Action OnLevelCompleted;

    public static void NotifyLevelCompleted()
    {
        OnLevelCompleted?.Invoke();
    }
}
