using UnityEngine;

namespace EnemyECS
{
    public struct Bullet
    {
        public Vector2 Position;
        public float Radius;
        public float Speed;
        public float Angle;
        public float Angular_Velocity;
        public float Lifetime;
        public bool Hostile;
        public bool Crit;

        public Bullet(Vector2 pos, float v1, float v2, float v3, float v4, float v5, bool v6, bool v7) : this()
        {
            Position = pos; Radius = v1; Speed = v2; Angle = v3; Angular_Velocity = v4; Lifetime = v5; Hostile = v6; Crit = v7;
        }
    }
}

