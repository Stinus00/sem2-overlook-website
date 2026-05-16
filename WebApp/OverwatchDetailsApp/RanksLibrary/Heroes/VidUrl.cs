using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class VidUrl
    {
        public string mp4 { get; set; }
        public string webm { get; set; }

        public VidUrl(string mp4, string webm)
        {
            this.mp4 = mp4;
            this.webm = webm;
        }
    }
}
