using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/PlayerStat")]
public class PlayerStatSO : ScriptableObject
{
    public float Movespeed;
    public float Dashspeed;
    public float SlideDeacc;
    [SerializedDictionary("InputActionType", "MaxCooldown")]
    public SerializedDictionary<InputActionType, float> ActionCD;
}
