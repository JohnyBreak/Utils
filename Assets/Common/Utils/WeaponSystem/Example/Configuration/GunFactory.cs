using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.WeaponSystem.Example
{
    public class GunFactory : IComponentFactory
    {
        public IWeaponComponent Create(WeaponComponentConfig c, BuildContext ctx)
            => new GunComponent();
    }
}