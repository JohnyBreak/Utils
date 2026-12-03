using System.Collections.Generic;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime.Configuration
{
    [CreateAssetMenu(menuName = "Weapons/Weapon Config", fileName = "WeaponConfig")]
    public class WeaponConfig : ScriptableObject
    {
        [SerializeReference] public List<WeaponComponentConfig> Components = new();
        //[SerializeReference] public List<AttachmentConfig> Attachments = new();
    }
}