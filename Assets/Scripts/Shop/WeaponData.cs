using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponID;     // Œ®“ªID£® ÷–¥£©
    public string weaponName;
    public int price;
    [TextArea]
    public string description;

    public GameObject weaponPrefab;
}