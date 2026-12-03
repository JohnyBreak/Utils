namespace Common.Utils.BulletSystem.Runtime
{
    public interface IBulletMoveStrategy
    {
        void Move(IBullet bullet, float deltaTime);
    }
}