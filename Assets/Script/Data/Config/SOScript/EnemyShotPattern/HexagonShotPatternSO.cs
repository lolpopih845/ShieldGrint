using System.Collections.Generic;
using EnemyECS;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/EnemyShotPattern/Hexagon")]
public class HexagonShotPatternSO : EnemyShotPatternSO
{
    public override List<Bullet> Shoot(ShootPayload payload)
    {
        List<Bullet> bullets = new();
        Vector2 pos = payload.enemy.Position;
        Vector2 dir2P = (Vector2)payload.player.transform.position - pos;
        float angle2P = Mathf.Atan2(dir2P.y, dir2P.x) * Mathf.Rad2Deg;

        float bulletSpeed = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletSpeed);
        float bulletNum = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletQuantity) + EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.BulletLength);
        float angle = angle2P;
        float inAcc = EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.SpecialProp);
        angle += Random.Range(-inAcc / 2, inAcc / 2);

        for (int length = 0; length < bulletNum; length++)
        {
            float speed = bulletSpeed - bulletSpeed * payload.bulletSO.LengthSpeedPerc * length / 100;
            Bullet bullet = new Bullet(
                pos, payload.bulletSO.Radius, speed, angle,
                0, Random.Range(payload.bulletSO.LifetimeMin, payload.bulletSO.LifetimeMax), true,
                Random.Range(0f, 100f) < EnemySystemManager.CalculateEnemyStat(payload.enemySO, EnemyStat.CritChance)
            );
            bullets.Add(bullet);
        }
        return bullets;
    }
}