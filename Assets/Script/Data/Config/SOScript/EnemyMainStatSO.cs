using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy/EnemyStatMain")]
public class EnemyMainStatSO : ScriptableObject
{
    public int startECSEntities = 5000;
    public float enemyTurningSpeed = 2f;
    public float enemySizePulseNoise = 0.1f;
    public float enemySizePulseSpeed = 1f;
    public float enemyDistancing = 3f;
    public float enemyWaveCD = 5f;
    public float enemyRadius = 0.75f;
    public float enemyRepluseForce = 3f;
    public float enemyStartFireTimeMin = 5f;
    public float enemyStartFireTimeMax = 10f;
    public Material enemyMaterial;


}
