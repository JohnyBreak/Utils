using System.Collections.Generic;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    using System.Collections.Generic;

    public class BuildContext
    {
        //private readonly List<StatModifier> _modifiers = new();
        //private readonly List<WeaponComponentConfig> _extraComponents = new();

        public WeaponConfig Source { get; }

        public BuildContext(WeaponConfig config)
        {
            Source = config;
            //foreach (var att in config.Attachments)
            //{
            //    _modifiers.AddRange(att.Modifiers);
            //    _extraComponents.AddRange(att.ExtraComponents);
            //}
        }

        // public float Resolve(string statKey, float baseValue, string componentId = null)
        // {
        //     float v = baseValue;
        //     foreach (var m in _modifiers)
        //     {
        //         if (m.StatKey != statKey) continue;
        //         if (m.TargetComponentId != null && m.TargetComponentId != componentId) continue;
        //
        //         v = m.Op switch
        //         {
        //             StatOp.Add      => v + m.Value,
        //             StatOp.Multiply => v * m.Value,
        //             StatOp.Set      => m.Value,
        //             _ => v
        //         };
        //     }
        //     return v;
        // }

        public IEnumerable<WeaponComponentConfig> AllComponents()
        {
            foreach (var c in Source.Components) yield return c;
            //foreach (var c in _extraComponents) yield return c;
        }
    }
}