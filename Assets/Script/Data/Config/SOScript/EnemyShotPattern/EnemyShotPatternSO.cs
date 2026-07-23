using System.Collections.Generic;
using EnemyECS;
using UnityEngine;

public struct ShootPayload
{
    public PlayerMain player;
    public Enemy enemy;
    public EnemySO enemySO;
    public BulletSO bulletSO;

    public ShootPayload(PlayerMain player, Enemy enemy, EnemySO enemySO, BulletSO bulletSO) : this()
    {
        this.player = player;
        this.enemy = enemy;
        this.enemySO = enemySO;
        this.bulletSO = bulletSO;
    }
}

public abstract class EnemyShotPatternSO : ScriptableObject
{
    public abstract List<Bullet> Shoot(ShootPayload payload);
}