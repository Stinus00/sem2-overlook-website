using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary
{
    public class Map
    {
        public string? name { get; set; }
        public string? screenshot { get; set; }
        public List<string>? gamemodes { get; set; }
        public string? location { get; set; }
        public string? country_code { get; set; }
    }
}
