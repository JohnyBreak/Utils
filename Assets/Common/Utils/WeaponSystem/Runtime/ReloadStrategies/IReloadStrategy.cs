using Common.Utils.Items.Runtime;

namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IReloadStrategy
    {
        void Reload(IItem magazine);
    }
}