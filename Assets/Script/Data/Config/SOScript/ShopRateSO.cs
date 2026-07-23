using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Shop/ShopRate")]
public class ShopRateSO : ScriptableObject
{
    [SerializedDictionary("EnemyStat", "Base")]
    public SerializedDictionary<EnemyStat, float> BasePrice;
    [SerializedDictionary("EnemyStat", "ADD")]
    public SerializedDictionary<EnemyStat, float> ADD_Inflation;

    [SerializedDictionary("EnemyStat", "MULT")]
    public SerializedDictionary<EnemyStat, float> MULT_Inflation;
    [SerializedDictionary("EnemyStat", "LevelSpawnRate")]
    public SerializedDictionary<EnemyStat, float> LevelSpawnRate;

    [SerializedDictionary("EnemyStat", "LevelCap")]
    public SerializedDictionary<EnemyStat, float> LevelCap;
}