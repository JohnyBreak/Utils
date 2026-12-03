using Common.Utils.BulletSystem.Runtime;
using Common.Utils.WeaponSystem.Example.Configuration;
using Common.Utils.WeaponSystem.Runtime;
using Common.Utils.WeaponSystem.Runtime.Exceptions;
using Common.Utils.WeaponSystem.Runtime.MediatorAdapters;
using BulletDefinition = Common.Utils.BulletSystem.Runtime.BulletDefinition;
using BulletType = Common.Utils.WeaponSystem.Runtime.BulletType;

namespace Common.Utils.WeaponSystem.Example
{
    public class BulletShootAdapter : IShootAdapter
    {
        private readonly IBulletSystem _bulletSystem; 

        public BulletShootAdapter(
            IBulletSystem bulletSystem)
        {
            _bulletSystem = bulletSystem;
        }

        public void OnShot(ShotInfo info)
        {
            // создать recoilService чтобы корректировать разброс
            // надо присылать сюда рекоил инфо
            // при смене оружия разброс сбрасывается
            
            BulletInfo bulletInfo = BulletInfo.ManyBulletShot(
                info.ShotPosition,
                info.Direction,
                new BulletDefinition(
                    GetType(info.Definition.Type), 
                    info.Definition.MaxDistance, 
                    info.Definition.Speed,
                    info.Definition.Damage),
                info.BulletAmount);
            
            _bulletSystem.HandleBullet(bulletInfo);
        }
        
        private BulletSystem.Runtime.BulletType  GetType(BulletType type)
        {
            switch (type)
            {
                case BulletType.Simple:
                    return BulletSystem.Runtime.BulletType.Simple;
            }

            throw new WeaponSystemException("Не смогли скачтить BulletType");
        }
    }
}