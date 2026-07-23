using UnityEngine;

[CreateAssetMenu(menuName = "Data/Bullet")]
public class BulletSO : ScriptableObject
{
    public float Radius;
    public float LifetimeMin;
    public float LifetimeMax;
    public float SpreadAngle;
    public float LengthSpeedPerc;
    public Sprite Sprite;
    public Material MaterialPlayer;
    public Material MaterialPlayerCrit;
    public Material MaterialEnemy;
    public Material MaterialEnemyCrit;
}
