using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Components/SimpleReloadConfig", fileName = "SimpleReloadConfig")]
    public class SimpleReloadConfig : WeaponComponentConfig
    {
        public float ReloadTime = 1.5f;
    }
}