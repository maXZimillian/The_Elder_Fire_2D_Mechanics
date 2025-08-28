using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventoryItemUI : MonoBehaviour
{
    public itemsBase item;

    private void Start()
    {
    }

    public void bindItem()
    {
        switch (item.Type)
        {
            case "Weapon":
                {
                    Debug.Log("Weapon");
                    GameObject
                        .Find("Hero")
                        .GetComponent<heroStats>()
                        .equipWeapon = item as itemsWeapon;
                    GameObject.Find("Hero").SendMessage("ChangeEquip");
                }
                break;
            case "Armor":
                {
                    Debug.Log("Armor");
                    GameObject
                        .Find("Hero")
                        .GetComponent<heroStats>()
                        .equipArmor = item as itemsArmor;
                    GameObject.Find("Hero").SendMessage("ChangeEquip");
                }
                break;
            case "Potion":
                {
                    Debug.Log("Potion");
                    //GameObject.Find("Hero").GetComponent<heroStats>().equipWeapon = item as itemsWeapon;
                }
                break;
            case "Acessory":
                {
                    Debug.Log("Acessory");
                    GameObject
                        .Find("Hero")
                        .GetComponent<heroStats>()
                        .equipAcessory = item as itemsAcessory;
                    GameObject.Find("Hero").SendMessage("ChangeEquip");
                }
                break;
            default:
                {
                    Debug.Log("other");
                }
                break;
        }
    }
}
