using Common.Utils.Items.Runtime;

namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IWeaponChangeListener
    {
        void Fire(IItem item);
    }
}