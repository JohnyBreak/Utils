using System;
using System.Collections.Generic;
using Common.Utils.BulletSystem.Runtime;
using Common.Utils.BulletSystem.Runtime.BulletProvider;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common.Utils.BulletSystem.External
{
    public class BulletProvider : IBulletProvider
    {
        private readonly Dictionary<BulletType, BulletView> _viewPrefabsMap;

        public BulletProvider(Dictionary<BulletType, BulletView> viewPrefabsMap)
        {
            _viewPrefabsMap = viewPrefabsMap;
        }

        public IBullet Get(
            BulletDefinition definition, 
            Vector3 shotPosition, 
            Vector3 direction)
        {
            if (!_viewPrefabsMap.TryGetValue(definition.Type, out var prefab))
            {
                throw new Exception($"No view for {definition.Type} bullet type");
            }
            
            var bullet = new Bullet();
            var newBulletView = Object.Instantiate(prefab, shotPosition, Quaternion.identity);
            newBulletView.transform.forward = direction;
            
            bullet.Initialize(
                definition, 
                shotPosition, 
                direction, 
                newBulletView);
            
            return bullet;
        }

        public void Release(IBullet bullet)
        {
            Object.Destroy(bullet.GetView().GameObject);
            bullet.Expire();
        }
    }
}