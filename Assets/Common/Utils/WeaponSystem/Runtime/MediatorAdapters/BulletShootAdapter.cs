using Common.Utils.BulletSystem.Runtime;

namespace Common.Utils.WeaponSystem.Runtime.MediatorAdapters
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
                info.Definition,
                info.BulletAmount);
            _bulletSystem.HandleBullet(bulletInfo);
        }
    }
}