using System;
using UnityEngine;

namespace Common.Utils.WeaponSystem.Runtime
{
    [Serializable]
    public abstract class WeaponComponentConfig : ScriptableObject
    {
        //[Tooltip("Опциональный ID, чтобы обвес мог адресно бить по этому компоненту")]
        //public string Id;
    }
}