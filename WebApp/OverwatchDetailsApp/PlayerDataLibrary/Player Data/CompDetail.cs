using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerDataLibrary
{
    public class CompDetail
    {
        public int season { get; set; }
        public Ranked tank { get; set; }
        public Ranked damage { get; set; }
        public Ranked support { get; set; }
        public Ranked open { get; set; }
    }
}
