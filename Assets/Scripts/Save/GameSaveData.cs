using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public List<string> boughtWeaponIDs = new List<string>();

    public string equippedWeaponID = "Weapon_004";   // 初始武器

    public int money = 300;     // 初始资金

    public int unlockedLevel = 1;   // 初始关卡
}
