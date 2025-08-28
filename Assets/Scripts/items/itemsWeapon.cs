using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
    CreateAssetMenu(
        fileName = "New WeaponData",
        menuName = "WeaponItem",
        order = 51)
]
public class itemsWeapon : itemsBase
{
    public float addedDamageMultiply;

    public int addedDamage;

    public int addedMagicDamage;

    public float addedMagicMultiply;

    public int addedMp;

    public bool Equiped;
}
