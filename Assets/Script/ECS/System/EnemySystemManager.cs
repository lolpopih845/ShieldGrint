using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

// Singleton system manager
namespace EnemyECS
{
    [System.Serializable]
    public struct EnemySO
    {
        public EnemyStatSO stat;
        public EnemyLevelSO level;
    }
    public struct RenderObject
    {
        public GameObject gameObject;
        public SpriteRenderer renderer;
        public Transform transform;

        public RenderObject(GameObject gameObject, SpriteRenderer sr, Transform transform) : this()
        {
            this.gameObject = gameObject;
            renderer = sr;
            this.transform = transform;
        }
    }
    public class EnemySystemManager : MonoBehaviour
    {
        [Header("ScriptableObject")]
        [SerializedDictionary("EnemyType", "EnemySO")]
        public SerializedDictionary<EnemyType, EnemySO> enemiesSO;
        [SerializeField] private BulletSO bulletSO;
        public EnemyMainStatSO enemyMainSO;

        [Header("Particle")]
        [SerializeField] private ParticleEventSO damageParticleEvent;
        [SerializeField] private ParticleEventSO coinParticleEvent;
        [SerializeField] private ParticleEventSO soulParticleEvent;

        [Header("Event")]
        [SerializeField] private EventSO playerHitEvent;
        [SerializeField] private IntEventSO playerDeflectEvent;

        [Header("Data")]
        [SerializeField] private FloatVariable soul;
        private readonly List<Bullet> bullets = new();
        private readonly List<Enemy> enemies = new();
        private readonly List<RenderObject> spriteRenderers = new();
        private readonly int[] enemies_count = new int[(int)EnemyType.Count];
        private readonly List<int> bullets_to_delete = new();
        private readonly List<int> enemies_to_delete = new();

        [Header("System")]
        private readonly List<EnemyECSSystemBase> systems = new();

        void Start()
        {
            systems.Add(new MovementSystem(bullets, enemies, enemiesSO, enemyMainSO));
            systems.Add(new SpawnSystem(enemies, enemiesSO, enemies_count, enemyMainSO));
            systems.Add(new EnemySystem(bullets, enemies, enemiesSO, bulletSO, enemyMainSO, coinParticleEvent, soulParticleEvent, soul, enemies_to_delete));
            systems.Add(new BulletSystem(bullets, bullets_to_delete));
            systems.Add(new CollisionSystem(bullets, enemies, enemiesSO, playerDeflectEvent, bullets_to_delete, damageParticleEvent, playerHitEvent));
            systems.Add(new RenderSystem(transform, bullets, enemies, spriteRenderers, enemiesSO, bulletSO, enemyMainSO));
            systems.Add(new GarbageCollector(bullets, enemies, enemies_count, bullets_to_delete, enemies_to_delete));
        }

        void OnEnable()
        {
            playerHitEvent.Register(PlayerHitHandling);
        }

        void OnDisable()
        {
            playerHitEvent.Unregister(PlayerHitHandling);
        }

        private void Update()
        {
            if (GameState.GameEnd) return;
            foreach (EnemyECSSystemBase system in systems)
            {
                system.Update(Time.deltaTime);
            }
            // Debug.Log(bullets.Count);
        }

        public static float CalculateEnemyStat(EnemySO enemySO, EnemyStat enemyStat)
        {
            return enemySO.stat.GetBaseStat(enemyStat) + enemySO.stat.GetUpgradeStat(enemyStat) * (enemySO.level.GetLevel(enemyStat) - 1);
        }

        private void PlayerHitHandling()
        {
            Invoke(nameof(RepluseEnemyAndDestroyBullet), 1.5f);
        }

        private void RepluseEnemyAndDestroyBullet()
        {
            Vector2 playerPos = GameState.Player.transform.position;
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                Vector2 dir = (enemy.Position - playerPos).normalized;
                enemy.Velocity = dir * enemyMainSO.enemyRepluseForce;
                enemy.FireCD += 3f;
                enemies[i] = enemy;
            }

            for (int i = 0; i < bullets.Count; i++)
            {
                bullets_to_delete.Add(i);
            }
        }
    }
}
