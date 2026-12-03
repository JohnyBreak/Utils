namespace Common.Utils.WeaponSystem.Example
{
    public interface IFireRateValidator
    {
        bool CanShoot(float lastShotTime, float fireRate);
    }
}