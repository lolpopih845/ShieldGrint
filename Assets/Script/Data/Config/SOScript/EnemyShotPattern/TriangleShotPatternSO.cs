using System.Collections.Generic;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/EnemyShotPattern/Triangle")]
public class TriangleShotPatternSO : EnemyShotPatternSO
{
    public override List<Bullet> Shoot(ShootPayload payload)
    {
        List<Bullet> bullets = new();
        Vector2 pos = payload.enemy.Position;
        Vector2 dir2P = (Vector2)payload.player.transform.position - pos;
        float angle2P = Mathf.Atan2(dir2P.y, dir2P.x) * Mathf.Rad2Deg;

        float bulletSpeed = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletSpeed);
        int side = -1 + 2 * Random.Range(0, 2);

        for (int quantity = 0; quantity < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletQuantity); quantity++)
        {
            float angle = angle2P + (quantity + 1) / 2 * payload.bulletSO.SpreadAngle * side * (quantity % 2);
            float inAcc = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.SpecialProp);
            for (int length = 0; length < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletLength); length++)
            {
                float speed = bulletSpeed - bulletSpeed * payload.bulletSO.LengthSpeedPerc * length / 100;
                Bullet bullet = new Bullet(
                    pos, payload.bulletSO.Radius,
                    speed,
                    angle + Random.Range(-inAcc / 2, inAcc / 2),
                    0, Random.Range(payload.bulletSO.LifetimeMin, payload.bulletSO.LifetimeMax), true,
                    Random.Range(0f, 100f) < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.CritChance)
                );
                bullets.Add(bullet);
            }
        }
        return bullets;
    }
}