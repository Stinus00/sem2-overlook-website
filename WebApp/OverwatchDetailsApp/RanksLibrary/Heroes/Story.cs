using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Story
    {
        public string summary { get; set; }
        public Media media { get; set; }
        public List<Chapter> chapters { get; set; }

        public Story(string summary, string type, string link, List<Chapter> chapters)
        { 
            this.summary = summary;
            this.media = new Media(type, link);
            this.chapters = chapters;
        }
    }
}
