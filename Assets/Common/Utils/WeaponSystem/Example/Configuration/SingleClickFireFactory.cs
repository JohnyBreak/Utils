using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class SingleClickFireFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            var cfg = (SingleClickFireConfig)c;
            //var rate = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
            return new SingleClickShootComponent(cfg.FireRate);
        }
    }
}