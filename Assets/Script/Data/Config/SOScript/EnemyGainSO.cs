using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Shop/EnemyGain")]
public class EnemyGainSO : ScriptableObject
{
    [SerializedDictionary("EnemyStat", "coin per level")]
    public SerializedDictionary<EnemyStat, float> Coin_per_level;

    [SerializedDictionary("EnemyStat", "soul per level")]
    public SerializedDictionary<EnemyStat, float> Soul_per_level;
}