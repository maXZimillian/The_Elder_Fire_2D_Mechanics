using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryAndUISystem : MonoBehaviour
{
    public heroStats heroStats;


#region UIObjects
    public Slider HpSlider;

    public Slider MpSlider;

    public Text HeroHpUI;

    public Text HeroMpUI;

    public Text HeroNameUIInv;

    public Text HeroLvlUIInv;

    public Text HeroNameUISpells;

    public Text HeroLvlUISpells;

    public Text ExpUI;

    public Text NewLvlExpUI;

    public Text ArmorUI;

    public Text DamageUI;

    public Text MagicDamageUI;

    public Text AbilityPointsUI;

    public Text MoneyUI;
#endregion



#region Inventory
    public List<GameObject> InventoryUI;

    public GameObject equipedHealPotionUI;

    public GameObject equipedManaPotionUI;

    public GameObject equipedWeaponUI;

    public GameObject equipedArmorUI;

    public GameObject equipedAcessoryUI;


#endregion


    public void UpdateHP()
    {
        HpSlider.value = heroStats.currHp;
        HeroHpUI.text = $"Здоровье: {heroStats.currHp}/{heroStats.tempMaxHp}";
    }

    public void UpdateMP()
    {
        MpSlider.value = heroStats.currMp;
        HeroMpUI.text = $"Мана: {heroStats.currMp}/{heroStats.tempMaxMp}";
    }

    public void UpdateExp()
    {
        ExpUI.text = $"Текущий опыт: {heroStats.currExp.ToString()}";
    }

    public void SetNameUI()
    {
        HeroNameUIInv.text = heroStats.heroName;
        HeroNameUISpells.text = heroStats.heroName;
    }

    public void UpdateUI()
    {
        HpSlider.maxValue = heroStats.tempMaxHp;
        MpSlider.maxValue = heroStats.tempMaxMp;
        HeroHpUI.text = $"Здоровье: {heroStats.currHp}/{heroStats.tempMaxHp}";
        HeroMpUI.text = $"Мана: {heroStats.currMp}/{heroStats.tempMaxMp}";
        HeroLvlUIInv.text = $"Уровень: {heroStats.level.ToString()}";
        HeroLvlUISpells.text = $"Уровень: {heroStats.level.ToString()}";
        ExpUI.text = $"Текущий опыт: {heroStats.currExp.ToString()}";
        NewLvlExpUI.text = $"До след. уровня: {heroStats.newLvlExp.ToString()}";
        ArmorUI.text = $"Броня: {heroStats.tempArmor.ToString()}";
        DamageUI.text = $"Физичекмий урон: {heroStats.tempDamage.ToString()}";
        MagicDamageUI.text =
            $"Магический урон: {heroStats.tempMagicDamage.ToString()}";
        AbilityPointsUI.text =
            $"Очков умений: {heroStats.abilityPoints.ToString()}";
    }

    public void UpdateMoney()
    {
        MoneyUI.text = heroStats.money.ToString();
    }

    public void InitEquipedItems()
    {
        InitHPPotion();
        InitMPPotion();
        InitAcessory();
        InitArmor();
        InitWeapon();
    }

    public void InitHPPotion()
    {
        if (heroStats.equipPotion1.sprite == null)
        {
            equipedHealPotionUI.GetComponent<Image>().enabled = false;
        }
        else
        {
            equipedHealPotionUI.GetComponent<Image>().enabled = true;
        }

        equipedHealPotionUI.GetComponent<InventoryItemUI>().item =
            heroStats.equipPotion1;

        equipedHealPotionUI.GetComponent<Image>().sprite =
            heroStats.equipPotion1.sprite;
    }

    public void InitMPPotion()
    {
        if (heroStats.equipPotion2.sprite == null)
        {
            equipedManaPotionUI.GetComponent<Image>().enabled = false;
        }
        else
        {
            equipedManaPotionUI.GetComponent<Image>().enabled = true;
        }

        equipedManaPotionUI.GetComponent<InventoryItemUI>().item =
            heroStats.equipPotion2;
        equipedManaPotionUI.GetComponent<Image>().sprite =
            heroStats.equipPotion2.sprite;
    }

    public void InitAcessory()
    {
        if (heroStats.equipAcessory.sprite == null)
        {
            equipedAcessoryUI.GetComponent<Image>().enabled = false;
        }
        else
        {
            equipedAcessoryUI.GetComponent<Image>().enabled = true;
        }

        equipedAcessoryUI.GetComponent<InventoryItemUI>().item =
            heroStats.equipAcessory;

        equipedAcessoryUI.GetComponent<Image>().sprite =
            heroStats.equipAcessory.sprite;
    }

    public void InitArmor()
    {
        if (heroStats.equipArmor.sprite == null)
        {
            equipedArmorUI.GetComponent<Image>().enabled = false;
        }
        else
        {
            equipedArmorUI.GetComponent<Image>().enabled = true;
        }

        equipedArmorUI.GetComponent<InventoryItemUI>().item =
            heroStats.equipArmor;

        equipedArmorUI.GetComponent<Image>().sprite =
            heroStats.equipArmor.sprite;
    }

    public void InitWeapon()
    {
        if (heroStats.equipWeapon.sprite == null)
        {
            equipedWeaponUI.GetComponent<Image>().enabled = false;
        }
        else
        {
            equipedWeaponUI.GetComponent<Image>().enabled = true;
        }

        equipedWeaponUI.GetComponent<InventoryItemUI>().item =
            heroStats.equipWeapon;
        equipedWeaponUI.GetComponent<Image>().sprite =
            heroStats.equipWeapon.sprite;
    }

    public void InitInventory()
    {
        int counter = 0;
        foreach (var item in InventoryUI)
        {
            itemsBase tempItem = heroStats.Inventory[counter];
            if (tempItem != null)
            {
                item.GetComponent<Button>().interactable = true;
                item.GetComponent<InventoryItemUI>().item = tempItem;
                item.GetComponent<Image>().sprite = tempItem.sprite;
            }
            else
            {
                item.GetComponent<Button>().interactable = false;
                Debug.Log("Item: " + counter + " is null");
            }
            counter++;
        }
    }
}
