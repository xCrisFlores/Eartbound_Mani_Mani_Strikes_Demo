using System.Collections.Generic;
using UnityEngine;

public class NessStats : MonoBehaviour
{
    public enum HealingItemType
    {
        None,
        Hamburguesa,
        Pizza
    }

    [Header("Nivel")]
    public int level = 1;

    [Header("Vida")]
    public int maxHP = 60;
    public int currentHP = 60;

    [Header("PSI")]
    public int maxPP = 0;
    public int currentPP = 0;

    [Header("Combate")]
    public int attack = 10;
    public int defense = 5;


    [Header("Bosses")]
    public bool beatFrankie = false;
    public bool beatStarman = false;
    public bool beatManiMani = false;

    [Header("Coleccionables")]
    public bool trashonnet = false;
    public bool giftonnet = false;
    public bool trashsh = false;
    public bool giftsh = false;
    public bool trashmoon = false;
    public bool giftmoon = false;

    public bool usetrashonnet = false;
    public bool usegiftonnet = false;
    public bool usetrashsh = false;
    public bool usegiftsh = false;
    public bool usetrashmoon = false;
    public bool usegiftmoon = false;

    private readonly List<HealingItemType> healingItems = new List<HealingItemType>();

    public int GetMaxHP()
    {

        int maxHp = maxHP;

        if (beatFrankie) maxHp += 30;
        if (beatStarman) maxHp += 60;

        return maxHp;
    }

    public void AddHealingItem(HealingItemType item)
    {
        if (item == HealingItemType.None) return;

        switch (item)
        {
            case HealingItemType.Hamburguesa:
                if (!trashonnet)
                {
                    trashonnet = true;
                    healingItems.Add(item);
                }
                break;

            case HealingItemType.Pizza:
                if (!trashsh)
                {
                    trashsh = true;
                    healingItems.Add(item);
                }
                break;
        }
    }

    public bool TryUseLastHealingItem(out string itemName, out int healAmount)
    {
        itemName = string.Empty;
        healAmount = 0;

        if (healingItems.Count == 0)
            return false;

        int lastIndex = healingItems.Count - 1;
        HealingItemType item = healingItems[lastIndex];
        healingItems.RemoveAt(lastIndex);

        switch (item)
        {
            case HealingItemType.Hamburguesa:
                trashonnet = false;
                itemName = "Hamburguesa";
                healAmount = 30;
                return true;

            case HealingItemType.Pizza:
                trashsh = false;
                itemName = "Pizza";
                healAmount = 50;
                return true;

            default:
                return false;
        }
    }

    public List<string> GetActivePowerUps()
    {
        List<string> activePowerUps = new List<string>();

        if (beatFrankie) activePowerUps.Add("curar");
        if (beatStarman) activePowerUps.Add("rockin");
        if (beatManiMani) activePowerUps.Add("shield");
        return activePowerUps;
    }

    public int GetMaxPP()
    {
        int pps = 0;

        if (beatFrankie) pps += 30;
        if (beatStarman) pps += 50;
        if (beatManiMani) pps += 70;

        return pps;
    }
    public int GetTotalAttack()
    {
        int total = attack;

        if (giftonnet) total += 5;

        if (trashmoon) total += 15;

        return total;
    }



    public int GetTotalDefense()
    {
        int total = defense;

        if (giftsh) total += 8;

        if (giftmoon) total += 10;

        return total;
    }

    public void ResetForNewGame()
    {
        level = 1;

        maxHP = 60;
        currentHP = 60;

        maxPP = 0;
        currentPP = 0;

        attack = 10;
        defense = 5;

        beatFrankie = false;
        beatStarman = false;
        beatManiMani = false;

        trashonnet = false;
        giftonnet = false;
        trashsh = false;
        giftsh = false;
        trashmoon = false;
        giftmoon = false;

        usetrashonnet = false;
        usegiftonnet = false;
        usetrashsh = false;
        usegiftsh = false;
        usetrashmoon = false;
        usegiftmoon = false;

        healingItems.Clear();
    }

}