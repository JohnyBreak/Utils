using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.WeaponSystem.Example
{
    public class HoldFireFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            var cfg = (HoldFireConfig)c;
            //var rate = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
            return new HoldShootComponent(cfg.FireRate);
        }
    }
}