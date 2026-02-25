using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponID;     // 唯一ID（手写）
    public string weaponName;
    public int price;
    [TextArea]
    public string description;

    public GameObject weaponPrefab;
    public Sprite icon;
}
