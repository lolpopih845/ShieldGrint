using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class GarbageCollector : EnemyECSSystemBase
    {
        private readonly List<Enemy> enemies;
        private readonly List<Bullet> bullets;
        private readonly int[] enemies_count = new int[(int)EnemyType.Count];
        private readonly List<int> bullets_to_delete;
        private readonly List<int> enemies_to_delete;

        // ECS with list --> No point for object pooling
        public GarbageCollector(List<Bullet> bullets, List<Enemy> enemies, int[] enemies_count, List<int> bullets_to_delete, List<int> enemies_to_delete)
        {
            this.enemies = enemies;
            this.bullets = bullets;
            this.enemies_count = enemies_count;
            this.enemies_to_delete = enemies_to_delete;
            this.bullets_to_delete = bullets_to_delete;
        }
        public override void Update(float dt)
        {
            for (int k = enemies_to_delete.Count - 1; k >= 0; k--)
            {
                int i = enemies_to_delete[k];
                if (i < 0 || i >= enemies.Count) continue;
                enemies_count[(int)enemies[i].enemyType]--;
                enemies[i] = enemies[^1];
                enemies.RemoveAt(enemies.Count - 1);
            }
            for (int k = bullets_to_delete.Count - 1; k >= 0; k--)
            {
                int i = bullets_to_delete[k];
                if (i < 0 || i >= bullets.Count) continue;
                bullets[i] = bullets[^1];
                bullets.RemoveAt(bullets.Count - 1);
            }
            enemies_to_delete.Clear();
            bullets_to_delete.Clear();
        }
    }
}
