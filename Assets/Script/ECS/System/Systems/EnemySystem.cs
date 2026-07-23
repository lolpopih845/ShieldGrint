using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class EnemySystem : EnemyECSSystemBase
    {
        private readonly List<Bullet> bullets;
        private readonly List<Enemy> enemies;
        private readonly Dictionary<EnemyType, EnemySO> enemiesSO;
        private readonly BulletSO bulletSO;
        private readonly EnemyMainStatSO enemyMainSO;
        private readonly PlayerMain player;
        private readonly ParticleEventSO coinParticleEvent;
        private readonly ParticleEventSO soulParticleEvent;
        private readonly FloatVariable soul;
        private readonly List<int> enemies_to_delete = new();

        public EnemySystem(List<Bullet> bullets, List<Enemy> enemies, Dictionary<EnemyType, EnemySO> enemiesSO, BulletSO bulletSO, EnemyMainStatSO enemyMainSO, ParticleEventSO coinParticleEvent, ParticleEventSO soulParticleEvent, FloatVariable soul, List<int> enemies_to_delete)
        {
            this.bullets = bullets;
            this.enemies = enemies;
            this.enemiesSO = enemiesSO;
            this.bulletSO = bulletSO;
            this.enemyMainSO = enemyMainSO;
            player = GameState.Player;
            this.coinParticleEvent = coinParticleEvent;
            this.soulParticleEvent = soulParticleEvent;
            this.soul = soul;
            this.enemies_to_delete = enemies_to_delete;
        }
        public override void Update(float dt)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                EnemySO enemySO = enemiesSO[enemy.enemyType];

                // Resize
                enemy.size = 1 + enemyMainSO.enemySizePulseNoise * Mathf.Sin(enemy.FireCD * enemyMainSO.enemySizePulseSpeed);

                // Dead
                if (enemy.Health <= 0)
                {
                    coinParticleEvent.Raise(new ParticlePayload(
                        ParticleType.Coin, enemy.Position,
                        enemySO.stat.color,
                        (Mathf.RoundToInt(enemySO.level.CoinDropMin), Mathf.RoundToInt(enemySO.level.CoinDropMax)),
                        (1, 1)
                    ));

                    soulParticleEvent.Raise(new ParticlePayload(
                        ParticleType.Soul, enemy.Position,
                        enemySO.stat.color,
                        (1, 1),
                        (1, 1)
                    ));

                    soul.Value += enemySO.level.Soul;
                    GameState.EnemyKilled++;

                    enemies_to_delete.Add(i);
                    continue;
                }

                // CD
                enemy.FireCD -= Time.deltaTime;
                enemy.HitCD -= Time.deltaTime;

                //Fire
                if (enemy.FireCD < 0)
                {
                    bullets.AddRange(enemiesSO[enemy.enemyType].stat.enemyShotPattern.Shoot(new ShootPayload(
                        player, enemy, enemiesSO[enemy.enemyType], bulletSO
                    )));
                    enemy.FireCD = EnemySystemManager.CalculateEnemyStat(enemiesSO[enemy.enemyType], EnemyStat.FireRate);
                }
                enemies[i] = enemy;
            }
        }
    }
}
