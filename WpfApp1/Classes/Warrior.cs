using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Classes
{
    public class Warrior
    {
        public double Health { get; set; }
        public Warrior(double Health) 
        { 
            this.Health = Health;   
        }
        public virtual void Damage(double damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }
    }
}
