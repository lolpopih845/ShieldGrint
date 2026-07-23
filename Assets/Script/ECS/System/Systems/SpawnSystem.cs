using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class SpawnSystem : EnemyECSSystemBase
    {
        private readonly List<Enemy> enemies;
        private readonly int[] enemies_count;
        private readonly Dictionary<EnemyType, EnemySO> enemiesSO;
        private readonly EnemyMainStatSO enemyMainStat;
        private readonly PlayerMain player;
        private float wave_current_cd = 0;

        public SpawnSystem(List<Enemy> enemies, Dictionary<EnemyType, EnemySO> enemiesSO, int[] enemies_count, EnemyMainStatSO enemyMainStat)
        {
            this.enemies = enemies;
            this.enemiesSO = enemiesSO;
            this.enemies_count = enemies_count;
            this.enemyMainStat = enemyMainStat;
            player = GameState.Player;
        }
        public override void Update(float dt)
        {
            wave_current_cd -= dt;
            if (wave_current_cd < 0)
            {
                for (int i = 0; i < (int)EnemyType.Count; i++)
                {
                    EnemyType enemyType = (EnemyType)i;
                    if (enemiesSO[enemyType].level.Unlock)
                    {
                        int spawnCount = (int)EnemySystemManager.CalculateEnemyStat(enemiesSO[enemyType], EnemyStat.SpawnRate);
                        while (spawnCount > 0 && enemies_count[i] < EnemySystemManager.CalculateEnemyStat(enemiesSO[enemyType], EnemyStat.SpawnMax))
                        {
                            Vector3 pos = player.transform.position + SelectPositionEdge();
                            enemies.Add(new Enemy(
                                    (EnemyType)i, pos, enemyMainStat.enemyRadius,
                                     EnemySystemManager.CalculateEnemyStat(enemiesSO[enemyType], EnemyStat.HP) * EnemySystemManager.CalculateEnemyStat(enemiesSO[enemyType], EnemyStat.HP_MULT),
                                     Random.Range(enemyMainStat.enemyStartFireTimeMin, enemyMainStat.enemyStartFireTimeMax)
                                ));
                            enemies_count[i]++;
                            spawnCount--;
                        }
                    }
                }
                wave_current_cd = enemyMainStat.enemyWaveCD;
            }
        }

        private Vector3 SelectPositionEdge()
        {
            int edge = Random.Range(0, 4);

            return edge switch
            {
                0 => (Vector3)new Vector2(-12 + Random.Range(0, 24), 8),
                1 => (Vector3)new Vector2(-12 + Random.Range(0, 24), -8),
                2 => (Vector3)new Vector2(-12, -8 + Random.Range(0, 16)),
                _ => (Vector3)new Vector2(12, -8 + Random.Range(0, 16)),
            };
        }
    }
}
