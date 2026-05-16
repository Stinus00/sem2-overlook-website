using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace PlayerDataLibrary.Hero_Data
{
    public class HeroStats
    {
        public General general { get; set; }
        public Roles roles { get; set; }
        public Heroes heroes { get; set; }
    }
}