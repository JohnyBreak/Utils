using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Components/HoldFireConfig", fileName = "HoldFireConfig")]
    public class HoldFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.1f;
    }
}