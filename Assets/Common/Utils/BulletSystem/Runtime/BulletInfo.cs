using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    public class BulletInfo
    {
        public Vector3 ShotPosition;
        public Vector3 Direction;
        public BulletDefinition Definition;
        public int BulletAmount;

        public static BulletInfo SimpleShot(
            Vector3 shotPosition,
            Vector3 direction,
            BulletDefinition definition)
        {
            return new BulletInfo()
            {
                ShotPosition = shotPosition, 
                Direction = direction,
                Definition = definition,
                BulletAmount = 1
            }; 
        }
        
        public static BulletInfo ManyBulletShot(
            Vector3 shotPosition,
            Vector3 direction,
            BulletDefinition definition,
            int bulletAmount)
        {
            return new BulletInfo()
            {
                ShotPosition = shotPosition,
                Direction = direction,
                Definition = definition,
                BulletAmount = bulletAmount
            }; 
        }
    }
}