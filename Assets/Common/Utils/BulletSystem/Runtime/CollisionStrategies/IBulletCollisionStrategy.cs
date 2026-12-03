using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    public interface IBulletCollisionStrategy
    {
        RaycastHit[] CastCollision(IBullet bullet);
    }
}