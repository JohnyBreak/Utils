using System;
using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.Equipment.Runtime
{
    public interface IWeaponEquipment
    {
        event Action<IWeapon> WeaponEquippedEvent;
        void EquipWeapon(IWeapon weapon);
        IWeapon GetCurrentWeapon();
    }
}