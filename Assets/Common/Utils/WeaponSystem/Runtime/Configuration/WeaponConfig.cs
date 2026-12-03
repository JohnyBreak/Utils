using System;
using System.Collections.Generic;
using Common.Utils.BulletSystem.Runtime;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Weapon Config", fileName = "WeaponConfig")]
    public class WeaponConfig : ScriptableObject
    {
        [SerializeReference] public List<WeaponComponentConfig> Components = new();
        //[SerializeReference] public List<AttachmentConfig> Attachments = new();
    }
    
    public abstract class WeaponComponentConfig : ScriptableObject
    {
        //[Tooltip("Опциональный ID, чтобы обвес мог адресно бить по этому компоненту")]
        //public string Id;
    }
    
    [CreateAssetMenu(menuName = "Weapons/GunComponentConfig", fileName = "GunComponentConfig")]
    public class GunComponentConfig : WeaponComponentConfig { }

    [CreateAssetMenu(menuName = "Weapons/SingleClickFireConfig", fileName = "SingleClickFireConfig")]
    public class SingleClickFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.2f;
    }
    
    [CreateAssetMenu(menuName = "Weapons/HoldFireConfig", fileName = "HoldFireConfig")]
    public class HoldFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.1f;
    }
    
    [CreateAssetMenu(menuName = "Weapons/ShotgunFireConfig", fileName = "ShotgunFireConfig")]
    public class ShotgunFireConfig : WeaponComponentConfig
    {
        public float FireRate = 0.5f;
        public int Pellets = 15;
        public float SpreadAngle = 15f;
    }
    
    [CreateAssetMenu(menuName = "Weapons/SimpleReloadConfig", fileName = "SimpleReloadConfig")]
    public class SimpleReloadConfig : WeaponComponentConfig
    {
        public float ReloadTime = 1.5f;
    }
    
    [CreateAssetMenu(menuName = "Weapons/BulletMagazineConfig", fileName = "BulletMagazineConfig")]
    public class BulletMagazineConfig : WeaponComponentConfig
    {
        public BulletConfig Bullet; // твой существующий SO
        public int Capacity = 10;
    }
}