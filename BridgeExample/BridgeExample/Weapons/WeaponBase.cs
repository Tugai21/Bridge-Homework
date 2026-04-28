using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BridgeExample.Enchantments;

namespace BridgeExample.Weapons
{
    public class WeaponBase
    {
        private IEnchantment enchantment;

        public IEnchantment Enchantment
        {
            get { return enchantment; }
            set { enchantment = value; }
        }

        public virtual void Wield()
        {
            enchantment.ApplyEffect();
        }
    }
}
