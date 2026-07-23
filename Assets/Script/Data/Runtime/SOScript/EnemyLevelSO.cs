using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy/EnemyLevel")]

public class EnemyLevelSO : RuntimeScriptableObject
{
    [SerializedDictionary("EnemyStat", "Level")]
    public SerializedDictionary<EnemyStat, int> level;
    public float GetLevel(EnemyStat enemyStat)
    {
        return level[enemyStat];
    }
    public void IncreaseLevel(EnemyStat enemyStat)
    {
        level[enemyStat]++;
    }
    [HideInInspector] public float CoinDropMin = 0.5f;
    [HideInInspector] public float CoinDropMax = 1.5f;
    [HideInInspector] public float Soul = 0;
    [HideInInspector] public bool Unlock = false;

    [SerializeField] private float StartCoinDropMin = 0.5f;
    [SerializeField] private float StartCoinDropMax = 1.5f;
    [SerializeField] private float StartSoulDrop = 0f;
    [SerializeField] private bool StartUnlock = false;


    protected override void OnReset()
    {
        level = new SerializedDictionary<EnemyStat, int>
        {
            [EnemyStat.HP] = 1,
            [EnemyStat.HP_MULT] = 1,
            [EnemyStat.Speed] = 1,
            [EnemyStat.FireRate] = 1,
            [EnemyStat.BulletSpeed] = 1,
            [EnemyStat.BulletLength] = 1,
            [EnemyStat.BulletQuantity] = 1,
            [EnemyStat.CritChance] = 1,
            [EnemyStat.SpawnRate] = 1,
            [EnemyStat.SpawnMax] = 1,
            [EnemyStat.SpecialProp] = 1
        };
        CoinDropMin = StartCoinDropMin;
        CoinDropMax = StartCoinDropMax;
        Soul = StartSoulDrop;
        Unlock = StartUnlock;
    }
}