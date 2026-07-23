using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy/EnemyStat")]
public class EnemyStatSO : ScriptableObject
{
    public EnemyType Type;
    [SerializedDictionary("EnemyStat", "stat")]
    public SerializedDictionary<EnemyStat, float> base_stat;
    [SerializedDictionary("EnemyStat", "stat")]
    public SerializedDictionary<EnemyStat, float> upgrade_stat;

    public float GetBaseStat(EnemyStat enemyStat)
    {
        return base_stat[enemyStat];
    }
    public float GetUpgradeStat(EnemyStat enemyStat)
    {
        return upgrade_stat[enemyStat];
    }
    public Sprite Sprite;
    public Color color;
    public EnemyShotPatternSO enemyShotPattern;
}
