using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Hitpoints
    {
        public double armor { get; set; }
        public double shields { get; set; }
        public double health { get; set; }
        public double total { get; set; }

        public Hitpoints(double armor, double shields, double health, double total)
        {
            this.armor = armor;
            this.shields = shields;
            this.health = health;
            this.total = total;
        }
    }
}
