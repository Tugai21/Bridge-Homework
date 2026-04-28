using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeExample.Enchantments
{
    public class IceEnchantment : IEnchantment
    {
        public void ApplyEffect()
        {
            Console.WriteLine("Applying ice enchantment effect!");
        }
    }
}
