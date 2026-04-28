using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeExample.Weapons
{
    public class Sword : WeaponBase
    {
        public override void Wield()
        {
            Console.Write("Swinging sword. ");
            base.Wield();
        }
    }
}
