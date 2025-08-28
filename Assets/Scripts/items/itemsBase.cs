using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
    CreateAssetMenu(
        fileName = "New BaseItemData",
        menuName = "BaseItem",
        order = 51)
]
public class itemsBase : ScriptableObject
{
    public string title;

    public string desc;

    public string cost;

    public bool Stackable;

    public string Type;

    public int level;

    public int count;

    public Sprite sprite;
}
