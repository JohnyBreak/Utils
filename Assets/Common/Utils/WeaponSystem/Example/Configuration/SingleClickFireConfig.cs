using Common.Utils.WeaponSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example
{
    [CreateAssetMenu(menuName = "Weapons/Components/SingleClickFireConfig", fileName = "SingleClickFireConfig")]
    public class SingleClickFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.2f;
    }
}