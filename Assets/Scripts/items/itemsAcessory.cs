using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
    CreateAssetMenu(
        fileName = "New AcessoryData",
        menuName = "AcessoryItem",
        order = 51)
]
public class itemsAcessory : itemsBase
{
    public int addedArmor;

    public float addedDamageMultiply;

    public int addedDamage;

    public int addedMagicDamage;

    public float addedMagicMultiply;

    public int addedHp;

    public int addedMp;

    public bool Equiped;
}
