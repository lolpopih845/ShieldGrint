using UnityEngine;
namespace EnemyECS
{
    public enum EnemyType : int
    {
        Triangle,
        Pentagon,
        Hexagon,
        Count
    }
    public struct Enemy
    {
        public EnemyType enemyType;
        public Vector2 Position;
        public float Radius;
        public float size;
        public float Health;
        public float FireCD;
        public float HitCD;
        public Vector2 Velocity;
        public Enemy(EnemyType enemyType, Vector2 Position, float Radius, float Health, float FireCD)
        {
            this.enemyType = enemyType;
            this.Position = Position;
            this.Radius = Radius;
            this.Health = Health;
            this.FireCD = FireCD;
            HitCD = 0;
            Velocity = new(0, 0);
            size = 1;
        }
    }
}
