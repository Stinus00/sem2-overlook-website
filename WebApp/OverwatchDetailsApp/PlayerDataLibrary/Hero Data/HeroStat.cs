using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerDataLibrary.Hero_Data
{
    public class HeroStat
    {
        public string? name { get; set; }
        public int games_played { get; set; }
        public int games_won { get; set; }
        public int games_lost { get; set; }
        public int time_played { get; set; }
        public double winrate { get; set; }
        public double kda { get; set; }
        public Total? total { get; set; }
        public Average? average { get; set; }

        public HeroStat() { }

        public HeroStat(string name, int games_played, int games_won, int time_played)
        {
            this.name = name;
            this.games_played = games_played;
            this.games_won = games_won;
            this.time_played = time_played;
        }

        public string[] GetInfoTest()
        {
            return [name!, games_played.ToString(), games_won.ToString(), time_played.ToString()];
        }
    }
}
