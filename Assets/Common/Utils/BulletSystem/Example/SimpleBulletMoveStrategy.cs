using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.BulletSystem.Example
{
    public class SimpleBulletMoveStrategy : IBulletMoveStrategy
    {
        public void Move(IBullet bullet, float deltaTime)
        {
            bullet.UpdatePreviousPosition();
            Vector3 displacement = bullet.GetVelocity() * deltaTime;
            bullet.SetCurrentPosition(bullet.GetPreviousPosition() + displacement);
            bullet.AddTraveledDistance(displacement.magnitude);
        }
    }
}