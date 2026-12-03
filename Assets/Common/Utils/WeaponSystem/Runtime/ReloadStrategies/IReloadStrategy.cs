namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IReloadStrategy
    {
        void Reload(IWeapon magazine);
    }
}