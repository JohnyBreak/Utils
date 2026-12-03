using Common.Utils.BulletSystem.Runtime;
using Common.Utils.BulletSystem.Runtime.DamageStrategies;
using Common.Utils.Damageable;
using UnityEngine;

namespace Common.Utils.BulletSystem.External
{
    public class SimpleDamageStrategy : IBulletDamageDeliveryStrategy
    {
        public void DeliverDamage(RaycastHit[] hits, IBullet bullet)
        {
            if (hits == null || hits.Length == 0)
            {
                return;
            }
            RaycastHit closestHit = hits[0];
            if (closestHit.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                var damage = new Common.Utils.Damageable.Damage(bullet.GetDamage());
                damageable.TakeDamage(damage);
            }
            bullet.Expire();
        }
    }
}