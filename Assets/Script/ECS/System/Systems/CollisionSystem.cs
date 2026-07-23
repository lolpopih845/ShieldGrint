using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace EnemyECS
{
    public class CollisionSystem : EnemyECSSystemBase
    {
        private readonly List<Enemy> enemies;
        private readonly List<Bullet> bullets;
        private readonly Dictionary<EnemyType, EnemySO> enemiesSO;
        private readonly IntEventSO playerDeflectEvent;
        private readonly List<int> bullets_to_delete;
        private readonly PlayerMain player;
        private readonly ShieldMain shield;
        private readonly SpatialHashGrid grid = new(5);
        private readonly ParticleEventSO damageParticleEvent;
        private readonly EventSO playerHitEvent;

        public CollisionSystem(List<Bullet> bullets, List<Enemy> enemies, Dictionary<EnemyType, EnemySO> enemiesSO, IntEventSO playerDeflectEvent, List<int> bullets_to_delete, ParticleEventSO damageParticleEvent, EventSO playerHitEvent)
        {
            this.bullets = bullets;
            this.enemies = enemies;
            this.enemiesSO = enemiesSO;
            this.playerDeflectEvent = playerDeflectEvent;
            this.bullets_to_delete = bullets_to_delete;
            player = GameState.Player;
            shield = GameState.Shield;
            this.damageParticleEvent = damageParticleEvent;
            this.playerHitEvent = playerHitEvent;
        }
        public override void Update(float dt)
        {
            Vector2 shieldPos = shield.transform.position;
            Vector2 sheildSize = shield.col.size;
            float shieldAngle = shield.angle;

            Vector2 playerPos = player.transform.position;
            Vector2 playerSize = player.col.size;

            grid.Build(enemies);
            for (int i = 0; i < bullets.Count; i++)
            {
                if (bullets[i].Hostile)
                {
                    if (!shield.OnDamage && CircleOBB(bullets[i].Position, bullets[i].Radius, shieldPos, sheildSize * 0.5f, shieldAngle))
                    {
                        // Reflect Bullet
                        if (!bullets[i].Crit || shield.Bashing)
                        {
                            Bullet b = bullets[i];
                            b.Hostile = false;

                            if (shield.Bashing) b.Angle = shieldAngle;
                            else
                            {
                                float rad = shieldAngle * Mathf.Deg2Rad;
                                Vector2 normal = new(Mathf.Cos(rad), Mathf.Sin(rad));
                                Vector2 shieldToBullet = b.Position - (Vector2)shieldPos;

                                if (Vector2.Dot(shieldToBullet, normal) > 0f)
                                    b.Angle = 2f * (shieldAngle - 90) - b.Angle;
                            }
                            bullets[i] = b;
                            playerDeflectEvent.Raise(bullets[i].Crit ? 1 : 0);
                        }
                    }
                    else if (CircleCollision(bullets[i].Position, bullets[i].Radius, playerPos, playerSize.x))
                    {
                        if (player.IsHitable())
                        {
                            playerHitEvent.Raise();
                            bullets_to_delete.Add(i);
                        }
                    }
                }
                else
                {
                    HitEnemy(i);
                }
            }
        }

        void HitEnemy(int b_index)
        {
            Vector2Int center = grid.WorldToCell(bullets[b_index].Position);

            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    if (!grid.TryGetCell(center + new Vector2(x, y), out List<int> list)) continue;

                    for (int i = 0; i < list.Count; i++)
                    {
                        Enemy enemy = enemies[list[i]];
                        if (enemy.HitCD > 0) continue;

                        if (CircleCollision(bullets[b_index].Position, bullets[b_index].Radius, enemy.Position, enemy.Radius))
                        {
                            // TODO : This is hardcoded
                            float damage = 3 + bullets[b_index].Speed * 2 + (bullets[b_index].Crit ? 0.5f : 0) * enemy.Health;
                            int particleDrop = (int)Mathf.Min(30, damage) - 2;
                            enemy.Health -= damage;
                            enemy.HitCD = 0.5f / bullets[b_index].Speed;
                            damageParticleEvent.Raise(new ParticlePayload(
                                ParticleType.Damage,
                                enemy.Position,
                                enemiesSO[enemy.enemyType].stat.color,
                                (particleDrop, particleDrop + 1), (0.5f, 0.75f)
                            ));
                            if (!bullets[b_index].Crit)
                            {
                                bullets_to_delete.Add(b_index);
                            }
                        }
                        enemies[list[i]] = enemy;
                    }
                }
            }
        }

        bool CircleCollision(Vector2 a, float ra, Vector2 b, float rb)
        {
            float r = ra + rb;
            return (a - b).sqrMagnitude <= r * r;
        }

        bool CircleOBB(Vector2 circle, float radius, Vector2 center, Vector2 halfSize, float rotation)
        {
            Vector2 local = circle - center;

            float cos = Mathf.Cos(-rotation * Mathf.Deg2Rad);
            float sin = Mathf.Sin(-rotation * Mathf.Deg2Rad);

            Vector2 p = new(local.x * cos - local.y * sin, local.x * sin + local.y * cos);

            float closestX = Mathf.Clamp(p.x, -halfSize.x, halfSize.x);

            float closestY = Mathf.Clamp(p.y, -halfSize.y, halfSize.y);

            float dx = p.x - closestX;
            float dy = p.y - closestY;

            return dx * dx + dy * dy <= radius * radius;
        }
    }

}
