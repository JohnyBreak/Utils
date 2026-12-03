using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime.BulletProvider
{
    public interface IBulletProvider
    {
        IBullet Get(BulletDefinition definition, Vector3 shotPosition, Vector3 direction);
        void Release(IBullet bullet);
    }
}