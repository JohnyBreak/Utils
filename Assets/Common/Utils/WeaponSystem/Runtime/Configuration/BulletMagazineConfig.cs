using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Components/BulletMagazineConfig", fileName = "BulletMagazineConfig")]
    public class BulletMagazineConfig : WeaponComponentConfig
    {
        public BulletConfig Bullet; // твой существующий SO
        public int Capacity = 10;
    }
}