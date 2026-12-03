namespace Common.Utils.WeaponSystem.Runtime
{
    public interface IStoppableAttackStrategy : IAttackStrategy
    {
        void Stop();
    }
}