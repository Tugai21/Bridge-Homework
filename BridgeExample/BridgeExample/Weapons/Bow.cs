using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgeExample.Weapons
{
    public class Bow : WeaponBase
    {
        public override void Wield()
        {
            Console.Write("Shooting arrow. ");
            base.Wield();
        }
    }
}
