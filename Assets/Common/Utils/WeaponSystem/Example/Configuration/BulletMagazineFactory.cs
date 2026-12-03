using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Example.Components;
using Common.Utils.WeaponSystem.Runtime;
using Common.Utils.WeaponSystem.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;
using Common.Utils.WeaponSystem.Runtime.Exceptions;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class BulletMagazineFactory : IComponentFactory
    {
        public IItemComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            var cfg = (BulletMagazineConfig)c;
            
            var def = new BulletDefinition(
                GetType(cfg.Bullet.Type),
                cfg.Bullet.MaxDistance,
                cfg.Bullet.Speed,
                cfg.Bullet.Damage);
            
            return new BulletMagazine(def, cfg.Capacity);
        }

        private BulletType GetType(BulletSystem.Runtime.BulletType type)
        {
            switch (type)
            {
                case BulletSystem.Runtime.BulletType.Simple:
                    return BulletType.Simple;
            }

            throw new WeaponSystemException("Не смогли скачтить BulletType");
        }
    }
}