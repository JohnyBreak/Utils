using Common.Utils.BulletSystem.Runtime;
using Common.Utils.WeaponSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Example
{
    [CreateAssetMenu(menuName = "Weapons/Components/BulletMagazineConfig", fileName = "BulletMagazineConfig")]
    public class BulletMagazineConfig : WeaponComponentConfig
    {
        public BulletConfig Bullet;
        public int Capacity = 10;
    }
}