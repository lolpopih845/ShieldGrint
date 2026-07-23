using AYellowpaper.SerializedCollections;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Shop/Shop")]
public class ShopSO : ScriptableObject
{
    [SerializedDictionary("EnemyType", "UnlockChance")]
    public SerializedDictionary<EnemyType, int> UnlockChance;
    public float coinBonus = 0.25f;
    public float soulBonus = 0.25f;
    public float coinMinPerc = 0.75f;
    public float coinMaxPerc = 1.5f;
    public int startRerollCost = 1;
    public int RerollInflation = 1;

    public int UnlockCost = 50;
}