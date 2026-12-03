namespace Common.Utils.WeaponSystem.Runtime
{
    public struct BulletDefinition
    {
        public BulletType Type;
        public float MaxDistance;
        public float Speed;
        public float Damage;
        
        public BulletDefinition(BulletType type,
            float maxDistance,
            float speed,
            float damage)
        {
            Type = type;
            MaxDistance = maxDistance;
            Speed = speed;
            Damage = damage;
        }
    }
}