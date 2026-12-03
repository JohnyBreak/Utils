using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime
{
    public struct ShotInfo
    {
        public Vector3 ShotPosition;
        public Vector3 Direction;
        public BulletDefinition Definition;
        public int BulletAmount;

        public static ShotInfo SingleShot(
            Vector3 shotPosition,
            Vector3 direction,
            BulletDefinition definition)
        {
            return new ShotInfo()
            {
                ShotPosition = shotPosition, 
                Direction = direction,
                Definition = definition,
                BulletAmount = 1
            }; 
        }
        
        public static ShotInfo ManyBulletShot(
            Vector3 shotPosition,
            Vector3 direction,
            BulletDefinition definition,
            int bulletAmount)
        {
            return new ShotInfo()
            {
                ShotPosition = shotPosition,
                Direction = direction,
                Definition = definition,
                BulletAmount = bulletAmount
            }; 
        }
    }
}