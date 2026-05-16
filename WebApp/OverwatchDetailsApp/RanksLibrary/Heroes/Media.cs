using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Media
    {
        public string type { get; set; }
        public string link { get; set; }

        public Media(string type, string link)
        {
            this.type = type;
            this.link = link;
        }
    }
}
