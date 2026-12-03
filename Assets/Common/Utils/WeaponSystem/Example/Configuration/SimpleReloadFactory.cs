using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class SimpleReloadFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            // при желании добавляешь ReloadTime в SimpleReloadComponent
            var cfg = (SimpleReloadConfig)c;
            return new SimpleReloadComponent( /* t */);
        }
    }
}