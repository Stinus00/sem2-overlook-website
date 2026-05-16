using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Interface
{
    public interface IDBInsertReview
    {
        public void AddReview(string Title, string Description, int UserID, string Location);
        public void EditReview(int id, string title, string description, int UserID, string location);
        public void RemoveReview(int id);
    }
}
