using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.BulletSystem.External
{
    public class BulletView : MonoBehaviour, IBulletView
    {
        public Vector3 Position
        {
            get => transform.position;
            set => transform.position = value;
        }

        public GameObject GameObject => gameObject;
    }
}