using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopWeaponSlot : MonoBehaviour
{
    public WeaponData weaponData;

    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text priceText;
    public GameObject soldObject;

    [Header("Selection Visual")]
    public GameObject selectionImage;

    public bool isSold;

    private void Start()
    {
        InitializeUI();
    }

    public void InitializeUI()
    {
        if (weaponData == null) return;

        nameText.text = weaponData.weaponName;
        priceText.text = weaponData.price.ToString();

        bool bought = SaveManager.Instance.IsWeaponBought(weaponData.weaponID);
        soldObject.SetActive(bought);
    }

    public void SetSold(bool value)
    {
        isSold = value;
        soldObject.SetActive(value);
    }

    public void SetSelected(bool selected)
    {
        if (selectionImage != null)
            selectionImage.SetActive(selected);

        if (selected)
        {
            transform.localScale = Vector3.one * 1.1f;
            transform.localRotation = Quaternion.Euler(0, 0, -2f);
        }
        else
        {
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
        }
    }
}
