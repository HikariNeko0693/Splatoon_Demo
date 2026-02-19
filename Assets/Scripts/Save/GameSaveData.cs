using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public List<string> boughtWeaponIDs = new List<string>();
    public int money = 300;   // 初始资金，可自行调整
}
