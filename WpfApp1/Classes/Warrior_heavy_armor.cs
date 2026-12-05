using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Classes
{
    public class Warrior_heavy_armor : Warrior
    {
        public Warrior_heavy_armor(double Health) : base(Health) { }
        public override void Damage(double damage)
        {
            Health -= damage * 0.8;
            if (Health < 0) Health = 0;
        }
    }
}
