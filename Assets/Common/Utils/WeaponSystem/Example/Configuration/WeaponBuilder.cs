using System;
using System.Collections.Generic;
using Common.Utils.Items.Runtime;
using Common.Utils.Items.Runtime.Components;
using Common.Utils.WeaponSystem.Runtime.Configuration;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    public class WeaponBuilder
    {
        private readonly Dictionary<Type, IComponentFactory> _factories = new();

        public WeaponBuilder Register(Type type, IComponentFactory factory)
        {
            _factories[type] = factory;
            return this;
        }

        public Item Build(WeaponConfig config)
        {
            var ctx = new BuildContext(config);
            var components = new List<IItemComponent>();

            foreach (var cfg in ctx.AllComponents())
            {
                if (_factories.TryGetValue(cfg.GetType(), out var factory))
                {
                    components.Add(factory.Create(cfg, ctx));
                }
                else
                {
                    Debug.LogWarning($"[WeaponBuilder] No factory for {cfg.GetType().Name}");
                }
            }

            return new Item(components);
        }
    }
}