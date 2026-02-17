using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class InventoryItem
{
    public string id;    // 唯一id，例如 "gun_ak47"
    public string name;  // 显示用名称

    public InventoryItem() { }
    public InventoryItem(string id, string name) { this.id = id; this.name = name; }
}

[Serializable]
public class PlayerData
{
    public string playerId;
    public List<InventoryItem> inventory = new List<InventoryItem>();
}

/// <summary>
/// Panel_Player 的控制脚本：
/// - 显示 playerId
/// - 管理本地存档（JSON）
/// - 简单的背包UI（增删）
/// 
/// 使用方式：把此脚本挂到 Panel_Player 根节点上，配置 UI 字段。
/// </summary>
public class PanelPlayerController : MonoBehaviour
{
    [Header("UI 引用")]
    public TextMeshProUGUI playerIdText;
    public Transform inventoryContent;   // 列表容器（垂直布局等）
    public GameObject inventoryItemPrefab; // 预制件：显示名字 + 删除按钮

    [Header("存档文件名（可改）")]
    public string saveFileName = "player_save.json";

    private PlayerData data;
    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    // 单例，方便外部调用（例如 Shop 在购买后直接调用 AddItem）
    public static PanelPlayerController Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        LoadOrCreate();
        RefreshUI();
    }

    #region 存档操作（JSON）
    public void LoadOrCreate()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                string json = File.ReadAllText(SavePath);
                data = JsonUtility.FromJson<PlayerData>(json);
                if (data == null) data = CreateNewData();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"读取存档失败：{e.Message}，将重建一个新的存档。");
                data = CreateNewData();
            }
        }
        else
        {
            data = CreateNewData();
            Save();
        }
    }

    private PlayerData CreateNewData()
    {
        var p = new PlayerData();
        p.playerId = GeneratePlayerId();
        return p;
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"已保存 player data 到 {SavePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"保存失败：{e.Message}");
        }
    }

    public void DeleteSave()
    {
        try
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
            data = CreateNewData();
            RefreshUI();
            Debug.Log("已删除存档并重置数据。");
        }
        catch (Exception e)
        {
            Debug.LogError($"删除存档失败：{e.Message}");
        }
    }
    #endregion

    #region 背包操作（API）
    public void AddItem(InventoryItem item)
    {
        if (item == null) return;
        // 如果想要同类合并，需要在这里实现（目前允许重复）
        data.inventory.Add(item);
        Save();
        RefreshUI();
    }

    public bool RemoveItemById(string id)
    {
        int idx = data.inventory.FindIndex(x => x.id == id);
        if (idx >= 0)
        {
            data.inventory.RemoveAt(idx);
            Save();
            RefreshUI();
            return true;
        }
        return false;
    }

    public bool HasItem(string id)
    {
        return data.inventory.Exists(x => x.id == id);
    }

    public PlayerData GetPlayerData()
    {
        return data;
    }
    #endregion

    #region UI 刷新
    private void RefreshUI()
    {
        if (playerIdText != null) playerIdText.text = $"Player ID: {data.playerId}";

        // 清空列表
        if (inventoryContent != null && inventoryItemPrefab != null)
        {
            for (int i = inventoryContent.childCount - 1; i >= 0; i--)
            {
                Destroy(inventoryContent.GetChild(i).gameObject);
            }

            // 重新生成
            for (int i = 0; i < data.inventory.Count; i++)
            {
                var it = data.inventory[i];
                var go = Instantiate(inventoryItemPrefab, inventoryContent);
                var ui = go.GetComponent<SimpleInventoryItemUI>();
                if (ui != null)
                {
                    ui.SetUp(it.name, () => {
                        // 删除回调
                        RemoveItemById(it.id);
                    });
                }
                else
                {
                    // 如果没有自定义 UI 脚本，就尝试寻找 Text
                    var tm = go.GetComponentInChildren<TextMeshProUGUI>();
                    if (tm != null) tm.text = it.name;
                }
            }
        }
    }
    #endregion

    #region 帮助函数
    private string GeneratePlayerId()
    {
        // 简单示例：时间戳 + 随机数，可根据需求换成用户名或服务器返回的id
        return DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "_" + UnityEngine.Random.Range(1000, 9999);
    }
    #endregion
}

/// <summary>
/// 一个非常简单的库存UI 组件：显示名字 + 删除按钮的绑定
/// 你可以把这个脚本挂在 inventoryItemPrefab 上，并在 Inspector 里绑定显示文本和按钮。
/// </summary>
public class SimpleInventoryItemUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Button removeButton;

    public void SetUp(string name, Action onRemove)
    {
        if (nameText != null) nameText.text = name;
        if (removeButton != null)
        {
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(() => onRemove?.Invoke());
        }
    }
}
