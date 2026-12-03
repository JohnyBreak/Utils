using Common.Utils.Items.Runtime;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime;
using Common.Utils.WeaponSystem.Runtime.AttackStrategies;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Helpers;
using Common.Utils.WeaponSystem.Runtime.MediatorAdapters;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example.Strategies
{
    public class SingleBulletShootStrategy : IAttackStrategy
    {
        private readonly IShootAdapter _adapter;
        private readonly IAimDirection _aimDirection;
        private readonly IShootPositionProvider _positionProvider;
        private float _lastShotTime = -999;
        private readonly IFireRateValidator _fireRateValidator;

        public SingleBulletShootStrategy(
            IShootAdapter adapter,
            IAimDirection aimDirection,
            IShootPositionProvider positionProvider,
            IFireRateValidator fireRateValidator)
        {
            _adapter = adapter;
            _aimDirection = aimDirection;
            _positionProvider = positionProvider;
            _fireRateValidator = fireRateValidator;
        }

        public void Attack(IItem item)
        {
            if (!item.TryGetComponent<IShootComponent>(out var shootComponent))
            {
                return;
            }
            
            if (!item.TryGetComponent<BulletMagazine>(out var magazineComponent))
            {
                return;
            }
            
            BulletMagazine magazine = (BulletMagazine)magazineComponent;
            IShootComponent shoot = (IShootComponent)shootComponent;
            
            if (!magazine.HasAmmo())
            {
                return;
            }

            if (!_fireRateValidator.CanShoot(_lastShotTime, shoot.GetFireRate()))
            {
                return;
            }

            ShotInfo shotInfo = ShotInfo.SingleShot(
                _positionProvider.Get(),
                _aimDirection.GetDirection(),
                magazine.GetBulletConfig());
            
            _adapter.OnShot(shotInfo);
            
            magazine.Consume();

            _lastShotTime = Time.time;
        }
    }
}