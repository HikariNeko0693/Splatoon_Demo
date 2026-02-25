using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class PlayerPageController : MonoBehaviour
{
    [Header("References")]
    public WeaponDatabase database;

    [Header("UI")]
    public Transform weaponGrid;
    public Button btnPrev;
    public Button btnNext;
    public TMP_Text pageText;

    [SerializeField] private Button[] weaponSlots;

    const int pageSize = 4;

    WeaponManager weaponManager;

    List<string> boughtWeaponIDs = new List<string>();
    int currentPage = 0;

    string originalWeaponID;
    string selectedWeaponID;

    void Awake()
    {
        weaponManager = FindObjectOfType<WeaponManager>();

        if (weaponManager == null)
            Debug.LogError("WeaponManager not found in scene.");
    }

    void OnEnable()
    {
        GameState.IsInputLocked = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        LoadOwnedWeapons();
        originalWeaponID = SaveManager.Instance.CurrentData.equippedWeaponID;
        selectedWeaponID = originalWeaponID;

        currentPage = 0;
        RefreshPage();
        Debug.Log("PlayerPage Enabled");
    }

    void LoadOwnedWeapons()
    {
        boughtWeaponIDs = SaveManager.Instance.CurrentData.boughtWeaponIDs;
    }

    void RefreshPage()
    {
        Debug.Log("=== RefreshPage called ===");

        int startIndex = currentPage * pageSize;

        for (int i = 0; i < weaponSlots.Length; i++)
        {
            int dataIndex = startIndex + i;
            Button slot = weaponSlots[i];

            Debug.Log($"Processing {slot.name}, dataIndex = {dataIndex}");

            if (dataIndex < boughtWeaponIDs.Count)
            {
                string id = boughtWeaponIDs[dataIndex];
                WeaponData data = database.Get(id);

                if (data == null)
                {
                    Debug.LogError("WeaponData not found for ID: " + id);
                    slot.gameObject.SetActive(false);
                    continue;
                }

                slot.gameObject.SetActive(true);

                // 设置名字
                Transform nameTf = slot.transform.Find("Name");
                if (nameTf != null)
                {
                    TMP_Text nameText = nameTf.GetComponent<TMP_Text>();
                    if (nameText != null)
                        nameText.text = data.weaponName;
                }

                // 设置图标
                Transform iconTf = slot.transform.Find("Icon");
                if (iconTf != null)
                {
                    Image iconImage = iconTf.GetComponent<Image>();
                    if (iconImage != null)
                        iconImage.sprite = data.icon;
                }

                // 绑定点击事件
                int capturedIndex = dataIndex;

                slot.onClick.RemoveAllListeners();
                slot.onClick.AddListener(() =>
                {
                    Debug.Log(">>> Button CLICKED, index = " + capturedIndex);
                    OnWeaponSelected(capturedIndex);
                });

                Debug.Log("Listener added to " + slot.name);
            }
            else
            {
                slot.gameObject.SetActive(false);
            }
        }

        UpdatePageText();
        UpdateButtonState();
        UpdateSelectionHighlight();
    }

    void UpdatePageText()
    {
        int totalPages = Mathf.CeilToInt((float)boughtWeaponIDs.Count / pageSize);
        pageText.text = $"{currentPage + 1}/{Mathf.Max(totalPages, 1)}";
    }

    void UpdateButtonState()
    {
        int totalPages = Mathf.CeilToInt((float)boughtWeaponIDs.Count / pageSize);

        btnPrev.interactable = currentPage > 0;
        btnNext.interactable = currentPage < totalPages - 1;
    }

    public void OnNextPage()
    {
        int totalPages = Mathf.CeilToInt((float)boughtWeaponIDs.Count / pageSize);
        if (currentPage < totalPages - 1)
        {
            currentPage++;
            RefreshPage();
        }
    }

    public void OnPrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            RefreshPage();
        }
    }

    void OnWeaponSelected(int index)
    {
        Debug.Log("=== OnWeaponSelected CALLED, index = " + index + " ===");

        selectedWeaponID = boughtWeaponIDs[index];

        Debug.Log("Selected weapon ID: " + selectedWeaponID);

        weaponManager.EquipWeapon(selectedWeaponID);

        UpdateSelectionHighlight();
    }

    public void CommitSelection()
    {
        if (selectedWeaponID != originalWeaponID)
        {
            SaveManager.Instance.CurrentData.equippedWeaponID = selectedWeaponID;
            SaveManager.Instance.Save();
        }
    }

    void UpdateSelectionHighlight()
    {
        Debug.Log("=== UpdateSelectionHighlight ===");

        int startIndex = currentPage * pageSize;

        for (int i = 0; i < weaponSlots.Length; i++)
        {
            int dataIndex = startIndex + i;
            Button slot = weaponSlots[i];

            Transform highlightTf = slot.transform.Find("Highlight");

            if (highlightTf == null)
            {
                Debug.LogError("Highlight not found in " + slot.name);
                continue;
            }

            if (dataIndex < boughtWeaponIDs.Count)
            {
                string id = boughtWeaponIDs[dataIndex];
                bool isSelected = id == selectedWeaponID;

                Debug.Log($"Slot {slot.name} | id = {id} | selected = {isSelected}");

                highlightTf.gameObject.SetActive(isSelected);
            }
            else
            {
                highlightTf.gameObject.SetActive(false);
            }
        }
    }
    void OnDisable()
    {
        GameState.IsInputLocked = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("PlayerPage Disabled - Input Restored");
    }
}
