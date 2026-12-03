using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class ShotgunFireFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            var cfg = (ShotgunFireConfig)c;
            //var rate   = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
            //var spread = ctx.Resolve("spread",   cfg.SpreadAngle, cfg.Id);
            //var pellets = (int)ctx.Resolve("pellets", cfg.Pellets, cfg.Id);
            return new ShotgunShootComponent(cfg.Pellets, cfg.FireRate, cfg.SpreadAngle);
        }
    }
}