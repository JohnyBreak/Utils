using System;

namespace Common.Utils.WeaponSystem.Runtime
{
    public class WeaponSystemException : Exception
    {
        public WeaponSystemException()
        {
        }

        public WeaponSystemException(string message) : base(message)
        {
        }

        public WeaponSystemException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}