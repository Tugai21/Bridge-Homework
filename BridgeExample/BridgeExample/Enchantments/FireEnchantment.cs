using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeExample.Enchantments
{
    public class FireEnchantment : IEnchantment
    {
        public void ApplyEffect()
        {
            Console.WriteLine("Applying fire enchantment effect!");
        }
    }
}
