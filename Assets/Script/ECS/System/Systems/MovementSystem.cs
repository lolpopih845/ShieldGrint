using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class MovementSystem : EnemyECSSystemBase
    {
        private readonly List<Bullet> bullets;
        private readonly List<Enemy> enemies;
        private readonly Dictionary<EnemyType, EnemySO> enemiesSO;
        private readonly EnemyMainStatSO enemyMainStat;
        private readonly PlayerMain player;

        public MovementSystem(List<Bullet> bullets, List<Enemy> enemies, Dictionary<EnemyType, EnemySO> enemiesSO, EnemyMainStatSO enemyMainStat)
        {
            this.bullets = bullets;
            this.enemies = enemies;
            this.enemiesSO = enemiesSO;
            this.enemyMainStat = enemyMainStat;
            player = GameState.Player;
        }
        public override void Update(float dt)
        {
            // Enemy Move Toward Player
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                EnemySO s0 = enemiesSO[enemy.enemyType];
                Vector2 dir = ((Vector2)player.transform.position - enemy.Position).normalized;
                float speed = EnemySystemManager.CalculateEnemyStat(s0, EnemyStat.Speed);
                enemy.Velocity = Vector2.MoveTowards(enemy.Velocity, dir * speed, dt * enemyMainStat.enemyTurningSpeed);
                if (Vector2.Distance(player.transform.position, enemy.Position) > enemyMainStat.enemyDistancing ||
                    Vector2.Dot(enemy.Velocity.normalized, dir.normalized) < 0)
                    enemy.Position += dt * enemy.Velocity;
                enemies[i] = enemy;
            }

            // Bullet Move Freely
            for (int i = 0; i < bullets.Count; i++)
            {
                Bullet bullet = bullets[i];
                Vector2 mov = new(bullet.Speed * Mathf.Cos(Mathf.Deg2Rad * bullet.Angle), bullet.Speed * Mathf.Sin(Mathf.Deg2Rad * bullet.Angle));
                bullet.Position += dt * mov;
                bullet.Angle += bullet.Angular_Velocity * dt;
                bullets[i] = bullet;
            }
        }
    }
}
