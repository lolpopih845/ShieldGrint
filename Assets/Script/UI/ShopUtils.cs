using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using EnemyECS;
using UnityEngine.InputSystem;
using System;
public static class ShopUtils
{
    private static Dictionary<EnemyType, EnemyStatSO> enemyStat;
    private static Dictionary<EnemyType, EnemyGainSO> enemyGains;
    private static Dictionary<EnemyType, ShopRateSO> shopRate;
    private static ShopSO shopStat;

    public static void InformStat(Dictionary<EnemyType, EnemyStatSO> stat, Dictionary<EnemyType, EnemyGainSO> gains, Dictionary<EnemyType, ShopRateSO> rate, ShopSO shop)
    {
        enemyStat = stat;
        enemyGains = gains;
        shopRate = rate;
        shopStat = shop;
    }

    public static int CalculateCost(EnemyType type, EnemyStat stat, EnemyLevelSO levelSO)
    {
        if (!levelSO.Unlock) return shopStat.UnlockCost;
        int level = levelSO.level[stat];

        float c1 = shopRate[type].BasePrice[stat] * Mathf.Pow(shopRate[type].MULT_Inflation[stat], level - 1);
        float sum = 0;
        for (int i = 1; i <= level - 1; i++)
        {
            sum += Mathf.Pow(shopRate[type].MULT_Inflation[stat], i);
        }
        return Mathf.RoundToInt(c1 + shopRate[type].ADD_Inflation[stat] * sum);
    }

    public static string AssignTitleText(EnemyStat stat, int level)
    {
        return $"{stat} LV : {level}";
    }

    public static string AssignSubtitleText(EnemyType type, EnemyStat stat)
    {
        string playerSide = "";
        if (stat != EnemyStat.SpawnRate) playerSide = $"<color=#efef22>Coin+{enemyGains[type].Coin_per_level[stat]}</color>  <color=#000000>Soul+{enemyGains[type].Soul_per_level[stat]}</color>";
        return playerSide;
    }

    public static (EnemyType, EnemyStat) ChooseUpgrade(Dictionary<EnemyType, EnemyLevelSO> enemyLevel)
    {
        List<int> pools = new();
        List<EnemyType> available = new();

        for (int i = 0; i < (int)EnemyType.Count; i++)
        {
            if (enemyLevel[(EnemyType)i].Unlock)
                available.Add((EnemyType)i);
            else
            {
                for (int n = 0; n < shopStat.UnlockChance[(EnemyType)i]; n++) pools.Add(-i);
            }
        }

        EnemyType type = available[UnityEngine.Random.Range(0, available.Count)];

        foreach (var (k, v) in shopRate[type].LevelSpawnRate)
        {
            if (shopRate[type].LevelCap[k] < enemyLevel[type].level[k]) continue;
            for (int i = 0; i < v; i++) pools.Add((int)k);
        }

        int result = pools[UnityEngine.Random.Range(0, pools.Count)];

        if (result < 0) return ((EnemyType)(-result), EnemyStat.HP);
        else return (type, (EnemyStat)result);
    }
}