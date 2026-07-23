using System.Collections.Generic;
using UnityEngine;

namespace EnemyECS
{
    public class RenderSystem : EnemyECSSystemBase
    {
        private readonly Transform motherT;
        private readonly List<Bullet> bullets;
        private readonly List<Enemy> enemies;
        private readonly List<RenderObject> spriteRenderers;
        private Dictionary<EnemyType, EnemySO> enemiesSO;
        private BulletSO bulletSO;
        private EnemyMainStatSO enemyMainSO;
        private MaterialPropertyBlock mpb = new();

        public RenderSystem(Transform motherT, List<Bullet> bullets, List<Enemy> enemies, List<RenderObject> spriteRenderers, Dictionary<EnemyType, EnemySO> enemiesSO, BulletSO bulletSO, EnemyMainStatSO enemyMainSO)
        {
            this.motherT = motherT;
            this.bullets = bullets;
            this.enemies = enemies;
            this.spriteRenderers = spriteRenderers;
            this.enemiesSO = enemiesSO;
            this.bulletSO = bulletSO;
            this.enemyMainSO = enemyMainSO;

            AllocateRenderObject(enemyMainSO.startECSEntities);
        }

        public override void Update(float dt)
        {
            AllocateRenderObject(enemies.Count + bullets.Count);

            int i = 0;
            for (; i < enemies.Count; i++)
            {
                RenderObject obj = spriteRenderers[i];
                if (!obj.gameObject.activeSelf) obj.gameObject.SetActive(true);
                obj.transform.position = enemies[i].Position;
                obj.renderer.sprite = enemiesSO[enemies[i].enemyType].stat.Sprite;

                obj.renderer.sharedMaterial = enemyMainSO.enemyMaterial;
                mpb.Clear();
                mpb.SetColor("_Color", enemiesSO[enemies[i].enemyType].stat.color);
                float maxHp = EnemySystemManager.CalculateEnemyStat(enemiesSO[enemies[i].enemyType], EnemyStat.HP) * EnemySystemManager.CalculateEnemyStat(enemiesSO[enemies[i].enemyType], EnemyStat.HP_MULT);
                mpb.SetFloat("_FillAmount", enemies[i].Health / maxHp);

                obj.renderer.SetPropertyBlock(mpb);
                spriteRenderers[i] = obj;

            }
            for (int j = 0; j < bullets.Count; j++, i++)
            {
                RenderObject obj = spriteRenderers[i];
                if (!obj.gameObject.activeSelf) obj.gameObject.SetActive(true);
                obj.transform.position = bullets[j].Position;

                if (obj.renderer.sprite != bulletSO.Sprite) obj.renderer.sprite = bulletSO.Sprite;

                obj.renderer.SetPropertyBlock(null);
                if (bullets[j].Hostile)
                    obj.renderer.sharedMaterial = bullets[j].Crit ? bulletSO.MaterialEnemyCrit : bulletSO.MaterialEnemy;
                else
                    obj.renderer.sharedMaterial = bullets[j].Crit ? bulletSO.MaterialPlayerCrit : bulletSO.MaterialPlayer;
                spriteRenderers[i] = obj;
            }
            for (; i < spriteRenderers.Count; i++)
            {
                if (spriteRenderers[i].gameObject.activeSelf) spriteRenderers[i].gameObject.SetActive(false);
            }
        }

        public void AllocateRenderObject(int amount)
        {
            while (spriteRenderers.Count < amount)
            {
                GameObject obj = new("Spr");
                obj.SetActive(false);
                obj.transform.SetParent(motherT);
                SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
                spriteRenderers.Add(new RenderObject(
                    obj,
                    sr,
                    obj.transform
                ));
            }
        }
    }
}
