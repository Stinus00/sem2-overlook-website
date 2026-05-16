using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Ability
    {
        public string name { get; set; }
        public string description { get; set; }
        public string icon { get; set; }
        public Video video { get; set; }
        public Ability(string name, string description, string icon, string thumbnail, string mp4, string webm) 
        { 
            this.name = name;
            this.description = description;
            this.icon = icon;
            video = new Video(thumbnail, mp4, webm);
        
        }
    }
}
