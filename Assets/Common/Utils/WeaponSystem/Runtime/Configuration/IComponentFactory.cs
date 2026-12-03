using Common.Utils.Items.Runtime.Components;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    public interface IComponentFactory
    {
        IItemComponent Create(WeaponComponentConfig config, BuildContext ctx);
    }
}