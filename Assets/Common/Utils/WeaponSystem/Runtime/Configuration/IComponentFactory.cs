namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IComponentFactory
    {
        IWeaponComponent Create(WeaponComponentConfig config, BuildContext ctx);
    }
}