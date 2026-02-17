using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUIController : MonoBehaviour
{
    [Header("Hierarchy 绑定（自动查找）")]
    public Transform goodsRoot;         // 指向 Shop_UI/ Goods
    public TMP_Text moneyText;          // Shop_UI/ Money (显示纯数字)
    public Transform shoppingRoot;      // Shop_UI/ Shopping （包含 Content 和 Failed）
    public TMP_Text shoppingContentText; // Shopping/ Content (用于确认文本，逐字)
    public TMP_Text shoppingFailedText;  // Shopping/ Failed (失败提示，逐字)

    [Header("玩家初始货币（首次启动有效）")]
    public int initialMoney = 1000;

    [Header("选中放大相关")]
    public float selectedScaleFactor = 1.12f;  // 选中时放大倍数
    public float scaleDuration = 0.18f;        // 缩放动画时长（秒）

    [Header("逐字播放设置")]
    public float charDelay = 0.03f; // 每字符延迟（秒），可在 Inspector 调整

    [Header("提示显示时长")]
    public float failedShowSeconds = 2f;

    public GunPreviewManager previewManager;

    // 内部数据结构
    class ItemUI
    {
        public Transform root;        // W1/W2...
        public TMP_Text priceText;
        public TMP_Text nameText;
        public Image soldImage;
        public TMP_Text descText;     // 描述文本来源：Goods/Describe 或 Wn/Describe
        public int price;
        public string id;            // 唯一 id
        public Vector3 originalLocalScale;
        public Coroutine scaleCoroutine;
    }

    List<ItemUI> items = new List<ItemUI>();
    int currentIndex = 0;
    bool inConfirm = false;
    int playerMoney = 0;
    HashSet<string> boughtSet = new HashSet<string>();

    // PlayerPrefs key
    const string KEY_MONEY = "Shop_PlayerMoney";
    const string KEY_BOUGHT = "Shop_BoughtList";

    void Start()
    {
        Debug.Log($"[ShopUI] Start: enabled={this.enabled}, gameObject.activeInHierarchy={gameObject.activeInHierarchy}");
        Debug.Log($"[ShopUI] previewManager field={(previewManager ? previewManager.name : "NULL")}, goodsRoot={(goodsRoot ? goodsRoot.name : "NULL")}");
        // 若 previewManager 未绑定，尝试自动查找场景中的 GunPreviewManager（方便临时排查）
        if (previewManager == null)
        {
            var found = FindObjectOfType<GunPreviewManager>();
            if (found != null)
            {
                previewManager = found;
                Debug.Log($"[ShopUI] 自动绑定 previewManager 到: {found.name}");
            }
            else
            {
                Debug.LogWarning("[ShopUI] 未找到 GunPreviewManager，请手动在 Inspector 绑上。");
            }
        }

        // 打印下 items 数量（说明 CollectItemsFromGoods 是否生效）
        Debug.Log($"[ShopUI] item count = {items.Count} (注意：若为 0 则说明 goodsRoot/结构可能没按预期配置)");
    }

    // 可从 Inspector 的右上菜单 (三点) 里选择 "Reset" / 或者在编辑器时手动点击该方法（ContextMenu）
    [ContextMenu("Debug_InvokeFirstItem")]
    public void Debug_InvokeFirstItem()
    {
        if (items.Count == 0)
        {
            Debug.LogWarning("[ShopUI] Debug_InvokeFirstItem: items 为空，无法测试。");
            return;
        }
        // 试着用第一个 item 的根物体作为参数（仅测试用）
        var prefabCandidate = items[0].root.gameObject;
        Debug.Log("[ShopUI] Debug_InvokeFirstItem -> 调用 OnWeaponSelected(" + prefabCandidate.name + ")");
        OnWeaponSelected(prefabCandidate);
    }


    void Awake()
    {
        // 自动查找节点（如果开发者没有手动绑定）
        if (goodsRoot == null)
        {
            var go = transform.Find("Goods");
            if (go) goodsRoot = go;
        }
        if (shoppingRoot == null)
        {
            var sr = transform.Find("Shopping");
            if (sr) shoppingRoot = sr;
        }
        if (shoppingContentText == null && shoppingRoot != null)
        {
            var ct = shoppingRoot.Find("Content");
            if (ct) shoppingContentText = ct.GetComponent<TMP_Text>();
        }
        if (shoppingFailedText == null && shoppingRoot != null)
        {
            var ft = shoppingRoot.Find("Failed");
            if (ft) shoppingFailedText = ft.GetComponent<TMP_Text>();
        }
        if (moneyText == null)
        {
            var mt = transform.Find("Money");
            if (mt) moneyText = mt.GetComponent<TMP_Text>();
        }

        // 读取/初始化数据
        LoadPlayerData();
        CollectItemsFromGoods();
        RefreshAllUI();

        // 默认第一个选中
        if (items.Count > 0)
        {
            SetSelectedIndex(0, instant: true);
        }

        // 初始隐藏 shopping 文本
        if (shoppingContentText) shoppingContentText.gameObject.SetActive(false);
        if (shoppingFailedText) shoppingFailedText.gameObject.SetActive(false);
        inConfirm = false;
    }

    void LoadPlayerData()
    {
        playerMoney = PlayerPrefs.GetInt(KEY_MONEY, initialMoney);
        string boughtJoined = PlayerPrefs.GetString(KEY_BOUGHT, "");
        boughtSet.Clear();
        if (!string.IsNullOrEmpty(boughtJoined))
        {
            var arr = boughtJoined.Split(',');
            foreach (var s in arr)
            {
                if (!string.IsNullOrEmpty(s)) boughtSet.Add(s);
            }
        }
    }

    void SavePlayerData()
    {
        PlayerPrefs.SetInt(KEY_MONEY, playerMoney);
        PlayerPrefs.SetString(KEY_BOUGHT, string.Join(",", boughtSet));
        PlayerPrefs.Save();
    }

    void CollectItemsFromGoods()
    {
        items.Clear();
        if (goodsRoot == null) return;

        // 先查找是否存在 Goods/Describe 作为统一描述容器
        Transform describeRoot = goodsRoot.Find("Describe");

        // 遍历 goodsRoot 的直接子对象，跳过 Describe 节点本身
        int idx = 0;
        foreach (Transform child in goodsRoot)
        {
            if (describeRoot != null && child == describeRoot)
                continue; // skip describe container

            var item = new ItemUI();
            item.root = child;
            item.id = child.name + "_" + idx; // 唯一 id（名字+索引）
            item.originalLocalScale = child.localScale;

            // 在 Wn 下寻找 Price/Name/Sold（向后兼容）
            var priceT = child.Find("Price");
            if (priceT) item.priceText = priceT.GetComponent<TMP_Text>();
            var nameT = child.Find("Name");
            if (nameT) item.nameText = nameT.GetComponent<TMP_Text>();
            var soldT = child.Find("Sold");
            if (soldT) item.soldImage = soldT.GetComponent<Image>();

            // 获取描述：优先使用 Goods/Describe/对应索引；若找不到则回退到 Wn/Describe
            TMP_Text desc = null;
            if (describeRoot != null)
            {
                if (idx < describeRoot.childCount)
                {
                    var descChild = describeRoot.GetChild(idx);
                    if (descChild != null) desc = descChild.GetComponent<TMP_Text>();
                }
                if (desc == null)
                {
                    var tryByName = describeRoot.Find(child.name);
                    if (tryByName != null) desc = tryByName.GetComponent<TMP_Text>();
                }
            }
            if (desc == null)
            {
                var descT = child.Find("Describe");
                if (descT) desc = descT.GetComponent<TMP_Text>();
            }
            item.descText = desc;

            // 解析价格（从 Price 文本读取 int），若解析失败设为 0
            int p = 0;
            if (item.priceText != null)
            {
                int.TryParse(FilterDigits(item.priceText.text), out p);
            }
            item.price = p;

            // 设置售出图片初始状态
            bool owned = boughtSet.Contains(item.id);
            if (item.soldImage != null) item.soldImage.gameObject.SetActive(owned);

            // Describe 初始隐藏（只在选中时显示）
            if (item.descText != null) item.descText.gameObject.SetActive(false);

            items.Add(item);
            idx++;
        }
    }

    // 去掉 price 文本中非数字字符（例如 "￥100"）
    string FilterDigits(string s)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (char c in s)
        {
            if (char.IsDigit(c)) sb.Append(c);
        }
        return sb.ToString();
    }

    void RefreshAllUI()
    {
        // Money 显示为纯数字（不带 ￥）
        if (moneyText) moneyText.text = playerMoney.ToString();

        // 每个 item 的 sold 显示
        foreach (var it in items)
        {
            bool owned = boughtSet.Contains(it.id);
            if (it.soldImage) it.soldImage.gameObject.SetActive(owned);

            // Price 文本保留原样（如果你在 Price 字段写的是 ￥100 或 100，解析无问题，但显示上保持你的文本内容）
            // 若你希望 Price 文本也去掉 ￥ 标记，可在此统一写 it.priceText.text = it.price.ToString();
            if (it.priceText != null)
            {
                // 统一显示纯数字（移除其它字符）
                it.priceText.text = it.price.ToString();
            }
        }
    }

    void Update()
    {
        if (!inConfirm)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                MoveSelection(-1);
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                MoveSelection(1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                OpenConfirm();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Y))
            {
                ConfirmBuy();
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                CancelBuy();
            }
        }
    }

    void MoveSelection(int delta)
    {
        if (items.Count == 0) return;
        int newIndex = (currentIndex + delta + items.Count) % items.Count;
        if (newIndex == currentIndex) return;
        SetSelectedIndex(newIndex, instant: false);
        //previewManager.ShowModel(weaponPrefab);
    }

    void SetSelectedIndex(int newIndex, bool instant)
    {
        if (newIndex < 0 || newIndex >= items.Count) return;

        // 把旧项缩放回原位并隐藏描述（并停止其逐字播放）
        var old = items[currentIndex];
        if (old != null)
        {
            if (old.scaleCoroutine != null) StopCoroutine(old.scaleCoroutine);
            if (instant) old.root.localScale = old.originalLocalScale;
            else old.scaleCoroutine = StartCoroutine(ScaleTo(old.root, old.originalLocalScale, scaleDuration));
            // 停止旧的逐字播放并隐藏描述
            if (old.descText != null)
            {
                TypewriterEffect.Stop(old.descText, showFull: false);
                old.descText.gameObject.SetActive(false);
            }
            // 停止旧的 name 的逐字（如果之前播放）
            if (old.nameText != null)
            {
                TypewriterEffect.Stop(old.nameText, showFull: true, fullText: old.nameText.text);
            }
        }

        // 选择新项
        currentIndex = newIndex;
        var now = items[currentIndex];

        // 放大到目标 scale
        Vector3 target = now.originalLocalScale * selectedScaleFactor;
        if (now.scaleCoroutine != null) StopCoroutine(now.scaleCoroutine);
        if (instant) now.root.localScale = target;
        else now.scaleCoroutine = StartCoroutine(ScaleTo(now.root, target, scaleDuration));

        // 逐字播放 name（如果存在）
        if (now.nameText != null)
        {
            string nameStr = now.nameText.text;
            now.nameText.text = ""; // 清空等待播放
            TypewriterEffect.Play(now.nameText, nameStr, charDelay, now.nameText.GetComponent<MonoBehaviour>());
        }

        // 逐字播放 describe（如果存在）
        if (now.descText != null)
        {
            string descStr = now.descText.text;
            now.descText.gameObject.SetActive(true);
            now.descText.text = "";
            TypewriterEffect.Play(now.descText, descStr, charDelay, now.descText.GetComponent<MonoBehaviour>());
        }
    }

    IEnumerator ScaleTo(Transform t, Vector3 target, float dur)
    {
        Vector3 from = t.localScale;
        float elapsed = 0f;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(from, target, Mathf.Clamp01(elapsed / dur));
            yield return null;
        }
        t.localScale = target;
    }

    void OpenConfirm()
    {
        if (items.Count == 0) return;
        inConfirm = true;
        var cur = items[currentIndex];

        // 打开确认时：隐藏所有 Describe，并停止其逐字播放（避免冲突）
        foreach (var it in items)
        {
            if (it.descText != null)
            {
                TypewriterEffect.Stop(it.descText, showFull: false);
                it.descText.gameObject.SetActive(false);
            }
            if (it.nameText != null)
            {
                TypewriterEffect.Stop(it.nameText, showFull: true, fullText: it.nameText.text);
            }
        }

        // 确认文字（逐字播放）
        if (shoppingContentText)
        {
            string itemName = cur.nameText != null ? cur.nameText.text : cur.root.name;
            string content = $"是否确定购买 {itemName} ？（价格 {cur.price}）  按 Y 确认，按 N 取消";
            shoppingContentText.gameObject.SetActive(true);
            shoppingContentText.text = "";
            TypewriterEffect.Play(shoppingContentText, content, charDelay, shoppingContentText.GetComponent<MonoBehaviour>());
        }

        if (shoppingFailedText) shoppingFailedText.gameObject.SetActive(false);
    }

    void CancelBuy()
    {
        inConfirm = false;

        // 停止确认的逐字并隐藏确认文本
        if (shoppingContentText != null)
        {
            TypewriterEffect.Stop(shoppingContentText, showFull: false);
            shoppingContentText.gameObject.SetActive(false);
        }

        // 取消时把当前也恢复到原始 scale 并隐藏描述（并停止其逐字）
        var cur = items[currentIndex];
        if (cur != null)
        {
            if (cur.scaleCoroutine != null) StopCoroutine(cur.scaleCoroutine);
            cur.scaleCoroutine = StartCoroutine(ScaleTo(cur.root, cur.originalLocalScale, scaleDuration));
            if (cur.descText != null)
            {
                TypewriterEffect.Stop(cur.descText, showFull: false);
                cur.descText.gameObject.SetActive(false);
            }
            // name 恢复为完整文本（如果正在播放，立即显示完整）
            if (cur.nameText != null)
            {
                TypewriterEffect.Stop(cur.nameText, showFull: true, fullText: cur.nameText.text);
            }
        }
    }

    void ConfirmBuy()
    {
        var cur = items[currentIndex];
        if (cur == null) return;

        if (boughtSet.Contains(cur.id))
        {
            // 已拥有，显示失败（并退出确认）
            ShowFailedOnce("已拥有此物品");
            inConfirm = false;
            // 隐藏确认文本并停止其逐字
            if (shoppingContentText != null)
            {
                TypewriterEffect.Stop(shoppingContentText, showFull: false);
                shoppingContentText.gameObject.SetActive(false);
            }
            return;
        }

        if (playerMoney >= cur.price)
        {
            playerMoney -= cur.price;
            boughtSet.Add(cur.id);
            SavePlayerData();
            RefreshAllUI();
            if (cur.soldImage) cur.soldImage.gameObject.SetActive(true);

            inConfirm = false;
            if (shoppingContentText != null)
            {
                TypewriterEffect.Stop(shoppingContentText, showFull: false);
                shoppingContentText.gameObject.SetActive(false);
            }

            // 购买后恢复 scale 并隐藏描述（并停止其逐字）
            if (cur.scaleCoroutine != null) StopCoroutine(cur.scaleCoroutine);
            cur.scaleCoroutine = StartCoroutine(ScaleTo(cur.root, cur.originalLocalScale, scaleDuration));
            if (cur.descText != null)
            {
                TypewriterEffect.Stop(cur.descText, showFull: false);
                cur.descText.gameObject.SetActive(false);
            }
            if (cur.nameText != null)
            {
                TypewriterEffect.Stop(cur.nameText, showFull: true, fullText: cur.nameText.text);
            }

            // Money 立即刷新为纯数字显示
            if (moneyText) moneyText.text = playerMoney.ToString();
        }
        else
        {
            // 金钱不足：只显示失败文案并退出确认（逐字）
            ShowFailedOnce("金钱不足，购买失败");
            inConfirm = false;
            if (shoppingContentText != null)
            {
                TypewriterEffect.Stop(shoppingContentText, showFull: false);
                shoppingContentText.gameObject.SetActive(false);
            }
        }
    }

    void ShowFailedOnce(string msg)
    {
        if (shoppingFailedText == null) return;

        // 确保确认文本和所有 Describe 被隐藏／停止
        if (shoppingContentText != null)
        {
            TypewriterEffect.Stop(shoppingContentText, showFull: false);
            shoppingContentText.gameObject.SetActive(false);
        }
        foreach (var it in items)
        {
            if (it.descText != null)
            {
                TypewriterEffect.Stop(it.descText, showFull: false);
                it.descText.gameObject.SetActive(false);
            }
            if (it.nameText != null)
            {
                TypewriterEffect.Stop(it.nameText, showFull: true, fullText: it.nameText.text);
            }
        }

        shoppingFailedText.gameObject.SetActive(true);
        shoppingFailedText.text = "";
        TypewriterEffect.Play(shoppingFailedText, msg, charDelay, shoppingFailedText.GetComponent<MonoBehaviour>());

        StopCoroutine(nameof(HideFailedCoroutine));
        StartCoroutine(nameof(HideFailedCoroutine));
    }

    IEnumerator HideFailedCoroutine()
    {
        yield return new WaitForSeconds(failedShowSeconds);
        if (shoppingFailedText)
        {
            // 停止逐字并隐藏
            TypewriterEffect.Stop(shoppingFailedText, showFull: false);
            shoppingFailedText.gameObject.SetActive(false);
        }

        // 保持失败后不自动恢复 Describe（按你之前的要求）
    }

    // 测试用：重置进度
    public void ResetShopData()
    {
        PlayerPrefs.DeleteKey(KEY_MONEY);
        PlayerPrefs.DeleteKey(KEY_BOUGHT);
        playerMoney = initialMoney;
        boughtSet.Clear();
        SavePlayerData();
        CollectItemsFromGoods();
        RefreshAllUI();
        if (items.Count > 0) SetSelectedIndex(0, instant: true);
    }

    public void OnWeaponSelected(GameObject weaponPrefab)
    {
        //if (previewManager != null)
        //    previewManager.ShowModel(weaponPrefab);
        Debug.Log("[ShopUI] OnWeaponSelected called. prefab=" + (weaponPrefab ? weaponPrefab.name : "NULL") +
              " previewManager=" + (previewManager ? previewManager.name : "NULL"));

        if (previewManager == null)
        {
            Debug.LogError("[ShopUI] previewManager 未绑定到 ShopUIController，请在 Inspector 里拖入 GunPreviewManager 对象。");
            return;
        }

        if (weaponPrefab == null)
        {
            Debug.LogWarning("[ShopUI] 传入的 weaponPrefab 为 null，检查你给按钮绑定的参数是否是 Prefab（不是场景实例）。");
            return;
        }

        previewManager.ShowModel(weaponPrefab);
    }
}



