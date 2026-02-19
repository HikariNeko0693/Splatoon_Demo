using UnityEngine;
using System.IO;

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
        }
        else
        {
            CurrentData = new GameSaveData();
            Save();
        }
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
        CurrentData = new GameSaveData();
        Save();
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
