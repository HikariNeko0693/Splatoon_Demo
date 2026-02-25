using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Weapon Database")]
public class WeaponDatabase : ScriptableObject
{
    public List<WeaponData> weapons;

    Dictionary<string, WeaponData> lookup;

    public void Init()
    {
        lookup = new Dictionary<string, WeaponData>();
        foreach (var w in weapons)
        {
            lookup[w.weaponID] = w;
        }
    }

    public WeaponData Get(string id)
    {
        if (lookup == null)
            Init();

        return lookup[id];
    }
}
