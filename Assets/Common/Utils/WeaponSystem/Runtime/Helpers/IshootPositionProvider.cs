using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Helpers
{
    public interface IShootPositionProvider
    {
        Vector3 Get();
    }
}