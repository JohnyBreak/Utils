using Common.Utils.WeaponSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example
{
    [CreateAssetMenu(menuName = "Weapons/Components/SimpleReloadConfig", fileName = "SimpleReloadConfig")]
    public class SimpleReloadConfig : WeaponComponentConfig
    {
        public float ReloadTime = 1.5f;
    }
}