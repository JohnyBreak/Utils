using Common.Utils.BulletSystem.Runtime;
using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Components;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    public interface IComponentFactory
    {
        IItemComponent Create(WeaponComponentConfig config, BuildContext ctx);
    }

    public class GunFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
            => new GunComponent();
    }

public class SingleClickFireFactory : IComponentFactory
{
    public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
    {
        var cfg = (SingleClickFireConfig)c;
        //var rate = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
        return new SingleClickShootComponent(cfg.FireRate);
    }
}

public class HoldFireFactory : IComponentFactory
{
    public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
    {
        var cfg = (HoldFireConfig)c;
        //var rate = ctx.Resolve("fireRate", cfg.FireRate, cfg.Id);
        return new HoldShootComponent(cfg.FireRate);
    }
}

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

public class SimpleReloadFactory : IComponentFactory
{
    public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
    {
        // при желании добавляешь ReloadTime в SimpleReloadComponent
        var cfg = (SimpleReloadConfig)c;
        return new SimpleReloadComponent(/* t */);
    }
}

public class BulletMagazineFactory : IComponentFactory
{
    public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
    {
        var cfg = (BulletMagazineConfig)c;
        var def = new BulletDefinition(
            cfg.Bullet.Type,
            cfg.Bullet.MaxDistance,
            cfg.Bullet.Speed,
            cfg.Bullet.Damage);
        return new BulletMagazine(def, cfg.Capacity);
    }
}
}