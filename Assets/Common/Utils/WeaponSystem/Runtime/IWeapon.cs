using System.Collections.Generic;

namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IWeapon
    {
        bool HasComponent<T>() where T : class, IWeaponComponent;
        bool TryGetComponent<T>(out IWeaponComponent component) where T : class, IWeaponComponent;
        IReadOnlyList<IWeaponComponent> GetComponents();

        void AddComponent(IWeaponComponent component);
        bool TryRemoveComponent(IWeaponComponent component);  
    }
}