using Common.Utils.WeaponSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example
{
    public class ShootPositionProvider : IShootPositionProvider
    {
        private readonly IWeaponView _view;

        public ShootPositionProvider(IWeaponView view)
        {
            _view = view;
        }

        public Vector3 Get()
        {
            return _view.GetShootPosition();
        }
    }
}