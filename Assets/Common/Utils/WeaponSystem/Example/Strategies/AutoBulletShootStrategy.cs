using System.Collections;
using Common.Utils.WeaponSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example
{
    public class AutoBulletShootStrategy : IStoppableAttackStrategy
    {
        private readonly IAttackStrategy _strategy;
        private readonly MonoBehaviour _coroutineProvider;
        private readonly IFireRateValidator _fireRateValidator;
        private Coroutine _coroutine;
        private float _lastShotTime = -999;

        public AutoBulletShootStrategy(
            IAttackStrategy strategy,
            MonoBehaviour coroutineProvider,
            IFireRateValidator fireRateValidator)
        {
            _strategy = strategy;
            _coroutineProvider = coroutineProvider;
            _fireRateValidator = fireRateValidator;
        }

        public void Attack(IWeapon weapon)
        {
            if (!weapon.HasComponent<IShootComponent>())
            {
                return;
            }
            
            Stop();
            _coroutine = _coroutineProvider.StartCoroutine(ShootRoutine(weapon));
        }

        public void Stop()
        {
            if (_coroutine != null)
            {
                _coroutineProvider.StopCoroutine(_coroutine);
            }
        }
        
        private IEnumerator ShootRoutine(IWeapon weapon) 
        {
            //TODO можно закэшировать для оптимизации
            // подписаться на смену оружия и кэшировать на смене
            
            if (!weapon.TryGetComponent<IShootComponent>(out var shootComponent))
            {
                yield break;
            }
            
            IShootComponent shoot = (IShootComponent)shootComponent;

            while (true)
            {
                if (!_fireRateValidator.CanShoot(_lastShotTime, shoot.GetFireRate()))
                {
                    yield return null;
                }

                _strategy.Attack(weapon);
                
                _lastShotTime = Time.time;
            }
        }
    }
}