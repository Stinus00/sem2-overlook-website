using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Models
{
    public class Review
    {
        private int id;
        private string title;
        private string description;
        private string postedBy;
        private int postedByID;
        private string location;
        private DateTime datePosted;
        private TempFileContent? tempFileContent;

        public Review(int id, string Title, string Description, string PostedBy, int PostedByID, string Location, DateTime datePosted) 
        {
            this.id = id;
            this.title = Title;
            this.description = Description;
            this.postedBy = PostedBy;
            this.postedByID = PostedByID;
            this.location = Location;
            this.datePosted = datePosted;
        }

        public void AddTempFileContent(TempFileContent tempFileContent)
        {
            this.tempFileContent = tempFileContent;
        }

        public string[] GetInfo()
        {
            return [id.ToString(), title, description, postedBy, postedByID.ToString(), location, datePosted.ToString("dd/MM/yyyy")];
        }

        public TempFileContent GetPFP()
        {
            return tempFileContent!;
        }
    }
}
