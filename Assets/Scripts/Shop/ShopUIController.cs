using UnityEngine;
using TMPro;

public class ShopUIController : MonoBehaviour
{
    [Header("Slots")]
    public ShopWeaponSlot[] slots;
    private int currentIndex = 0;

    [Header("Typewriter")]
    public Typewriter typewriter;
    public TMP_Text descriptionText;

    [Header("Shopping UI")]
    public GameObject shoppingRoot;
    public TMP_Text shoppingContentText;
    public TMP_Text shoppingFailedText;

    [Header("Money UI")]
    public TMP_Text moneyText;

    [Header("Texts")]
    [TextArea] public string purchasePrompt = "是否购买该武器？\nY 确认   N 取消";
    [TextArea] public string failedPrompt = "金币不足";

    private bool isShopping = false;
    private bool isFailedState = false;

    private ShopWeaponSlot CurrentSlot => slots[currentIndex];

    void Start()
    {
        shoppingRoot.SetActive(false);
        foreach (var s in slots)    // 更新当前售出情况以保证enter不会在售出对象上触发
        {
            bool bought = SaveManager.Instance.CurrentData.boughtWeaponIDs
                          .Contains(s.weaponData.weaponID);

            s.SetSold(bought);
        }
        UpdateMoneyUI();
        SelectSlot(0);
    }

    void Update()
    {
        HandleNavigation();

        if (!isShopping)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if (!CurrentSlot.isSold)
                {
                    EnterShopping();
                }
            }
        }
        else
        {
            HandleShoppingInput();
        }

        // 测试重置
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveManager.Instance.ResetSave();

            foreach (var s in slots)
                s.SetSold(false);

            UpdateMoneyUI();
            SelectSlot(currentIndex);
        }
    }

    // 武器选择
    void HandleNavigation()
    {
        if (isShopping) return;

        if (Input.GetKeyDown(KeyCode.A))
            ChangeSlot(-1);

        if (Input.GetKeyDown(KeyCode.D))
            ChangeSlot(1);
    }

    void ChangeSlot(int dir)
    {
        currentIndex += dir;

        if (currentIndex < 0)
            currentIndex = slots.Length - 1;

        if (currentIndex >= slots.Length)
            currentIndex = 0;

        SelectSlot(currentIndex);
    }

    void SelectSlot(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            bool isCurrent = (i == index);

            slots[i].SetSelected(isCurrent);
        }

        isFailedState = false;
        PlayDescription();
    }

    void PlayDescription()
    {
        HideAllText();

        descriptionText.gameObject.SetActive(true);

        typewriter.SetTarget(descriptionText);
        typewriter.Play(CurrentSlot.weaponData.description);
    }

    // 进入购买
    void EnterShopping()
    {
        isShopping = true;
        isFailedState = false;

        shoppingRoot.SetActive(true);

        HideAllText();
        shoppingContentText.gameObject.SetActive(true);

        typewriter.SetTarget(shoppingContentText);
        typewriter.Play(purchasePrompt);
    }

    void HandleShoppingInput()
    {
        if (isFailedState)
            return;

        if (Input.GetKeyDown(KeyCode.Y))
            TryPurchase();

        if (Input.GetKeyDown(KeyCode.N))
            ExitShopping();
    }

    // 购买逻辑
    void TryPurchase()
    {
        var save = SaveManager.Instance.CurrentData;
        var data = CurrentSlot.weaponData;

        if (save.money >= data.price)
        {
            save.money -= data.price;
            SaveManager.Instance.BuyWeapon(data.weaponID);

            CurrentSlot.SetSold(true);
            UpdateMoneyUI();

            ExitShopping();
        }
        else
        {
            ShowFailed();
        }
    }

    void ShowFailed()
    {
        isFailedState = true;

        HideAllText();
        shoppingFailedText.gameObject.SetActive(true);

        typewriter.SetTarget(shoppingFailedText);
        typewriter.Play(failedPrompt);
    }

    void ExitShopping()
    {
        isShopping = false;
        shoppingRoot.SetActive(false);

        PlayDescription();
    }

    // UI辅助
    void HideAllText()
    {
        descriptionText.gameObject.SetActive(false);
        shoppingContentText.gameObject.SetActive(false);
        shoppingFailedText.gameObject.SetActive(false);
    }

    void UpdateMoneyUI()
    {
        moneyText.text = SaveManager.Instance.CurrentData.money.ToString();
    }
}
