using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    public interface IBulletDamageDeliveryStrategy
    {
        void DeliverDamage(RaycastHit[] hits, IBullet bullet);
    }
}