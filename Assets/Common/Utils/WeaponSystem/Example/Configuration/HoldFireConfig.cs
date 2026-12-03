using Common.Utils.WeaponSystem.Runtime.Configuration;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Components/HoldFireConfig", fileName = "HoldFireConfig")]
    public class HoldFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.1f;
    }
}