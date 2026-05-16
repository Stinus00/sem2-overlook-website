using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Video
    {
        public string thumbnail { get; set; }
        public VidUrl url { get; set; }

        public Video(string thumbnail, string mp4, string webm) 
        { 
            this.thumbnail = thumbnail;
            this.url = new VidUrl(mp4, webm);
        }
    }
}
