using Common.Utils.BulletSystem.Runtime;
using Common.Utils.Items.Runtime.Components;

namespace Common.Utils.WeaponSystem.Runtime.Components
{
    public class BulletMagazine : IItemComponent
    {
        private readonly BulletDefinition _definition;
        private readonly int _capacity;
        private int _current;
        
        public BulletMagazine(BulletDefinition definition, int capacity)
        {
            _definition = definition;
            _capacity = capacity;
            _current = _capacity;
        }
        
        public BulletDefinition GetBulletConfig()
        {
            return _definition;
        }
        
        public int GetCapacity()
        {
            return _capacity;
        }

        public void Fill(int bulletsAmount)
        {
            if (bulletsAmount <= 0)
            {
                return;
            }

            _current += bulletsAmount;

            if (_current > _capacity)
            {
                _current = _capacity;
            }
        }

        public void Consume()
        {
            if (_current <= 0)
            {
                return;
            }

            _current--;
            
            if (_current < 0)
            {
                _current = 0;
            }
        }

        public bool HasAmmo()
        {
            return _current > 0;
        }

        public int GetCurrentAmmo()
        {
            return _current;
        }
    }
}