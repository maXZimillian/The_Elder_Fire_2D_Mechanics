using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
    CreateAssetMenu(
        fileName = "New PotionData",
        menuName = "PotionItem",
        order = 51)
]
public class itemsPotion : itemsBase
{
    public int restoringHp;

    public int restoringMp;

    public bool Equiped;
}
