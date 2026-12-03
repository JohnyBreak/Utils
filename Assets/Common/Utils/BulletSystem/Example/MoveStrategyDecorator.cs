using System.Collections.Generic;
using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.BulletSystem.Example
{
    public class MoveStrategyDecorator : IBulletMoveStrategy
    {
        private readonly Dictionary<BulletType, IBulletMoveStrategy> _strategies;

        public MoveStrategyDecorator(Dictionary<BulletType, IBulletMoveStrategy> strategies)
        {
            _strategies = strategies;
        }

        public void Move(IBullet bullet, float deltaTime)
        {
            if (!_strategies.TryGetValue(bullet.GetBulletType(), out var strategy))
            {
                Debug.LogError($"No move strategy for type {bullet.GetType()}. bullet is expired");
                bullet.Expire();
                return;
            }

            strategy.Move(bullet, deltaTime);
        }
    }
}