using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    [CreateAssetMenu(menuName = "Bullets/BulletConfig", fileName = "BulletConfig")]
    public class BulletConfig : ScriptableObject
    {
        public BulletType Type;
        public float MaxDistance;
        public float Speed;
        public float Damage;
    }
}