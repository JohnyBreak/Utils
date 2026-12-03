using Common.Utils.WeaponSystem.Runtime;
using Common.Utils.WeaponSystem.Runtime.Helpers;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example.Helpers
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