using System;
using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.Equipment.Runtime
{
    public class Equipment : IWeaponEquipment
    {
        public event Action<IWeapon> WeaponEquippedEvent;
        
        private IWeapon _currentWeapon;

        public IWeapon GetCurrentWeapon()
        {
            return _currentWeapon;
        }
        
        public void EquipWeapon(IWeapon weapon)
        {
            if (!weapon.HasComponent<IWeaponComponent>())
            {
                return;
            }

            //check if it is weapon
            _currentWeapon = weapon;
            WeaponEquippedEvent?.Invoke(weapon);
        }
    }
}