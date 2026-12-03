using UnityEngine;

namespace Common.Utils.BulletSystem.Runtime
{
    public interface IBulletView
    {
        public Vector3 Position { get; set; }
        public GameObject GameObject { get; }
    }
}