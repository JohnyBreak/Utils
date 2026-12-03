using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class GunFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
            => new GunComponent();
    }
}