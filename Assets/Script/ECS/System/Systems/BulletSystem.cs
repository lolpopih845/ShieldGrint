using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class BulletSystem : EnemyECSSystemBase
    {
        private readonly List<Bullet> bullets;
        private readonly List<int> bullets_to_delete;

        public BulletSystem(List<Bullet> bullets, List<int> bullets_to_delete)
        {
            this.bullets = bullets;
            this.bullets_to_delete = bullets_to_delete;
        }
        public override void Update(float dt)
        {
            for (int i = 0; i < bullets.Count; i++)
            {
                Bullet b = bullets[i];
                b.Lifetime -= Time.deltaTime;
                if (b.Lifetime <= 0)
                    bullets_to_delete.Add(i);
                bullets[i] = b;
            }
        }
    }
}
