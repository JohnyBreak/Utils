using System;
using System.Collections.Generic;

namespace Common.Utils.WeaponSystem.Runtime
{
    public class Weapon : IWeapon
    {
        private readonly List<IWeaponComponent> _components = new List<IWeaponComponent>();

        public Weapon(List<IWeaponComponent> components)
        {
            foreach (var component in components)
            {
                ValidateComponent(component);
            }
            
            _components = components;
        }

        public bool HasComponent<T>() where T : class, IWeaponComponent
        {
            foreach (var component in _components)
            {
                if (component is T)
                {
                    return true;
                }
            }

            return false;
        }

        public bool TryGetComponent<T>(out IWeaponComponent component) where T : class, IWeaponComponent
        {
            foreach (var innerComponent in _components)
            {
                if (innerComponent is T target)
                {
                    component = target;
                    return true;
                }
            }

            component = null;
            return false;
        }

        public IReadOnlyList<IWeaponComponent> GetComponents()
        {
            return _components;
        }

        public void AddComponent(IWeaponComponent component)
        {
            ValidateComponent(component);

            _components?.Add(component);
        }

        public bool TryRemoveComponent(IWeaponComponent component)
        {
            ValidateComponent(component);
            
            return _components.Remove(component);
        }

        private void ValidateComponent(IWeaponComponent component)
        {
            if (component == null)
            {
                throw new ArgumentNullException(nameof(component));
            }
        }
    }
}