using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
    CreateAssetMenu(
        fileName = "New ArmorData",
        menuName = "ArmorItem",
        order = 51)
]
public class itemsArmor : itemsBase
{
    public int addedArmor;

    public int addedDamage;

    public int addedMagicDamage;

    public int addedHp;

    public int addedMp;

    public bool Equiped;
}
