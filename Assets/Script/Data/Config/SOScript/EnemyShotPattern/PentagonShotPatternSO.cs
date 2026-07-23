using System.Collections.Generic;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/EnemyShotPattern/Pentagon")]
public class PentagonShotPatternSO : EnemyShotPatternSO
{
    public override List<Bullet> Shoot(ShootPayload payload)
    {
        List<Bullet> bullets = new();
        Vector2 pos = payload.enemy.Position;
        float bulletSpeed = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletSpeed);
        int maxQ = (int)EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletQuantity);

        for (int quantity = 0; quantity < maxQ; quantity++)
        {
            float angle = quantity * (360 / maxQ);
            for (int length = 0; length < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletLength); length++)
            {
                float speed = bulletSpeed - bulletSpeed * payload.bulletSO.LengthSpeedPerc * length / 100;
                Bullet bullet = new(
                    pos, payload.bulletSO.Radius,
                    speed, angle,
                    EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.SpecialProp),
                    Random.Range(payload.bulletSO.LifetimeMin, payload.bulletSO.LifetimeMax), true,
                    Random.Range(0f, 100f) < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.CritChance)
                );
                bullets.Add(bullet);
            }
        }
        return bullets;
    }
}