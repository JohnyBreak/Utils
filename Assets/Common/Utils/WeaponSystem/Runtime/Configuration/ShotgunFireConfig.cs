using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Components/ShotgunFireConfig", fileName = "ShotgunFireConfig")]
    public class ShotgunFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.5f;
        public int Pellets = 15;
        public float SpreadAngle = 15f;
    }
}