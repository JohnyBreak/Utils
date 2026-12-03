using Common.Utils.WeaponSystem.Runtime;

namespace Common.Utils.WeaponSystem.Example
{
    public class SimpleReloadFactory : IComponentFactory
    {
        public IWeaponComponent Create(WeaponComponentConfig c, BuildContext ctx)
        {
            // при желании добавляешь ReloadTime в SimpleReloadComponent
            var cfg = (SimpleReloadConfig)c;
            return new SimpleReloadComponent( /* t */);
        }
    }
}