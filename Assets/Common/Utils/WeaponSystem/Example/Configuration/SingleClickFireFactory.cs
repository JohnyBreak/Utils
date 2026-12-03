using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.WeaponSystem.Example
{
    public class SingleClickFireFactory : IComponentFactory
    {
        public IWeaponComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            var cfg = (SingleClickFireConfig)c;
            //var rate = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
            return new SingleClickShootComponent(cfg.FireRate);
        }
    }
}