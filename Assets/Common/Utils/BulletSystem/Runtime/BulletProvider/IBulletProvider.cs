using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    public interface IBulletProvider
    {
        IBullet Get(BulletDefinition definition, Vector3 shotPosition, Vector3 direction);
        void Release(IBullet bullet);
    }
}