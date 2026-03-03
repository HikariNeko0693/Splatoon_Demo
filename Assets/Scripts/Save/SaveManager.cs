using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public GameSaveData CurrentData;

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            savePath = Application.persistentDataPath + "/save.json";
            Debug.Log(savePath);

            Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            CurrentData = JsonUtility.FromJson<GameSaveData>(json);

            // 安全校验（防止旧存档字段缺失）
            if (CurrentData.boughtWeaponIDs == null)
                CurrentData.boughtWeaponIDs = new List<string>();

            if (CurrentData.unlockedLevel <= 0)
                CurrentData.unlockedLevel = 1;
        }
        else
        {
            CreateNewSave();
        }
    }

    private void CreateNewSave()
    {
        CurrentData = new GameSaveData();

        // ===== 初始化默认武器 =====
        CurrentData.boughtWeaponIDs.Add("Weapon_004");
        CurrentData.boughtWeaponIDs.Add("Weapon_005");
        CurrentData.boughtWeaponIDs.Add("Weapon_006");

        CurrentData.equippedWeaponID = "Weapon_004";

        Save();
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(CurrentData, true);
        File.WriteAllText(savePath, json);
    }

    public bool IsWeaponBought(string id)
    {
        return CurrentData.boughtWeaponIDs.Contains(id);
    }

    public void BuyWeapon(string id)
    {
        if (!CurrentData.boughtWeaponIDs.Contains(id))
        {
            CurrentData.boughtWeaponIDs.Add(id);
            Save();
        }
    }

    public void ResetSave()
    {
        CreateNewSave();
    }

    public void AddMoney(int amount)
    {
        CurrentData.money += amount;
        Save();
    }

    public bool TrySpendMoney(int amount)
    {
        if (CurrentData.money >= amount)
        {
            CurrentData.money -= amount;
            Save();
            return true;
        }
        return false;
    }
}
