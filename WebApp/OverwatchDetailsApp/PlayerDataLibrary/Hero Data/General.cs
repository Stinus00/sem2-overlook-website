using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerDataLibrary.Hero_Data
{
    public class General
    {
        public int games_played { get; set; }
        public int games_won { get; set; }
        public int games_lost { get; set; }
        public int time_played { get; set; }
        public double winrate { get; set; }
        public double kda { get; set; }
        public Total total { get; set; }
        public Average average { get; set; }
    }
}
