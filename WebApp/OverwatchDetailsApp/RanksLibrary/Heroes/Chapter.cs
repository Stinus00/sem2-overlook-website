using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RanksLibrary.Heroes
{
    public class Chapter
    {
        public string title { get; set; }
        public string content { get; set; }
        public string picture { get; set; }

        public Chapter(string title, string content, string picture) 
        { 
            this.title = title;
            this.content = content;
            this.picture = picture;
        }
    }
}
