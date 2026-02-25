using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    public Transform weaponHolder;

    Dictionary<string, GameObject> weaponMap =
        new Dictionary<string, GameObject>();

    string currentWeaponID;

    void Awake()
    {
        weaponMap.Clear();

        foreach (Transform child in weaponHolder)
        {
            WeaponIdentity id = child.GetComponent<WeaponIdentity>();

            if (id == null)
            {
                Debug.LogWarning(child.name + " missing WeaponIdentity");
                continue;
            }

            weaponMap.Add(id.weaponID, child.gameObject);
            child.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        var data = SaveManager.Instance.CurrentData;

        // 如果列表为空，说明是新档
        if (data.boughtWeaponIDs.Count == 0)
        {
            data.boughtWeaponIDs.Add("Weapon_004");
            data.boughtWeaponIDs.Add("Weapon_005");
            data.boughtWeaponIDs.Add("Weapon_006");
            data.equippedWeaponID = "Weapon_004";
            SaveManager.Instance.Save();
        }

        EquipWeapon(data.equippedWeaponID);
    }

    public void EquipWeapon(string weaponID)
    {
        if (!weaponMap.ContainsKey(weaponID))
        {
            Debug.LogError("Weapon not found: " + weaponID);
            return;
        }

        foreach (var w in weaponMap.Values)
            w.SetActive(false);

        weaponMap[weaponID].SetActive(true);

        currentWeaponID = weaponID;
    }

    public string GetCurrentWeaponID()
    {
        return currentWeaponID;
    }
}
