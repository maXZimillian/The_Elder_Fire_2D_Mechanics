using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heroStats : MonoBehaviour
{
    public InventoryAndUISystem UISystem;


#region Stats
#region BaseStats
    public string heroName;

    public int currHp;

    public int maxHp;

    public int currMp;

    public int maxMp;

    public int level;

    public int currExp;

    public int newLvlExp;

    public int Damage;

    public int magicDamage;


#endregion



#region Inventory
    public List<itemsBase> Inventory;

    public int money;
#endregion



#region  EqupedItems
    public itemsArmor equipArmor;

    public itemsWeapon equipWeapon;

    public itemsAcessory equipAcessory;

    public itemsPotion equipPotion1;

    public itemsPotion equipPotion2;
#endregion



#region multiplyAndArmor
    public int Armor;

    public float expMultiply;

    public float damageMultiply;

    public float magicDamageMultiply;
#endregion


    public List<QuestBase> QuestList;


#region Ability
    public List<AbilityBase> AbilityList;

    public int abilityPoints;
#endregion
#endregion



#region  tempStats
    public int tempMaxHp;

    public int tempMaxMp;

    public float tempDamageMultiply;

    public float tempMagicDamageMultiply;

    public int tempDamage;

    public int tempArmor;

    public int tempMagicDamage;
#endregion


    private void Start()
    {
        StatsCounter();
        UISystem.SetNameUI();
        UISystem.UpdateUI();
        UISystem.InitEquipedItems();
        UISystem.InitInventory();
    }

    public void LevelUp()
    {
        ++level;
        ++abilityPoints;
        StatsUp();
        newLvlExp = Mathf.RoundToInt(newLvlExp * expMultiply);
        UISystem.UpdateUI();
    }

    public void StatsUp()
    {
        // при доработке сделать кейс в зависимости от уровня
        maxHp = maxHp + 10;
        maxMp = maxMp + 10;
        Damage = Damage + 5;
        magicDamage = magicDamage + 10;
        Armor = Armor + 2;
        StatsCounter();
        currHp = tempMaxHp;
        currMp = tempMaxMp;
    }

    public void StatsCounter()
    {
        if (equipAcessory == null)
        {
            equipAcessory = new itemsAcessory();
            Debug.Log (equipAcessory);
        }
        if (equipArmor == null)
        {
            equipArmor = new itemsArmor();
            Debug.Log (equipArmor);
        }
        if (equipWeapon == null)
        {
            equipWeapon = new itemsWeapon();
            Debug.Log (equipWeapon);
        }
        tempMaxHp = maxHp + equipAcessory.addedHp + equipArmor.addedHp;
        tempMaxMp =
            maxMp +
            equipAcessory.addedMp +
            equipArmor.addedMp +
            equipWeapon.addedMp;
        tempDamage =
            Damage +
            equipAcessory.addedDamage +
            equipArmor.addedDamage +
            equipWeapon.addedDamage;
        tempDamageMultiply =
            damageMultiply +
            equipAcessory.addedDamageMultiply +
            equipWeapon.addedDamageMultiply;
        tempMagicDamage =
            magicDamage +
            equipAcessory.addedMagicDamage +
            equipArmor.addedMagicDamage +
            equipWeapon.addedMagicDamage;
        tempMagicDamageMultiply =
            equipAcessory.addedMagicMultiply + equipWeapon.addedMagicMultiply;
        tempArmor = Armor + equipArmor.addedArmor + equipAcessory.addedArmor;
    }

    public void ManaReduce(int ManaCost)
    {
        if (currMp < ManaCost)
        {
            currMp = 0;
        }
        else
        {
            currMp -= ManaCost;
        }
        UISystem.UpdateMP();
    }

    public void ManaIncreace(itemsPotion Potion)
    {
        if (currMp + Potion.restoringMp > tempMaxMp)
        {
            currMp = tempMaxMp;
        }
        else
        {
            currMp += Potion.restoringMp;
        }
        UISystem.UpdateMP();
    }

    public void HPReduce(int Damage)
    {
        if (currHp < Damage)
        {
            currHp = 0;
        }
        else
        {
            currHp -= Damage;
        }
        UISystem.UpdateHP();
    }

    public void HPIncreace(itemsPotion Potion)
    {
        if (currHp + Potion.restoringHp > tempMaxHp)
        {
            currHp = tempMaxHp;
        }
        else
        {
            currHp += Potion.restoringHp;
        }
        UISystem.UpdateHP();
    }

    public void TakeDamage(int Damage)
    {
        // Damage = Damage / Armor;
        HPReduce (Damage);
    }

    public void ChangeEquip()
    {
        StatsCounter();
        UISystem.UpdateUI();
        UISystem.InitEquipedItems();
    }

    public void ExpIncrease(int Exp)
    {
        if (currExp + Exp >= newLvlExp)
        {
            currExp = (currExp + Exp - newLvlExp);
            LevelUp();
        }
        else
        {
            currExp += Exp;
            UISystem.UpdateExp();
        }
    }

    public void MoneyIncrease(int Money)
    {
        money += Money;
        UISystem.UpdateMoney();
    }
}
