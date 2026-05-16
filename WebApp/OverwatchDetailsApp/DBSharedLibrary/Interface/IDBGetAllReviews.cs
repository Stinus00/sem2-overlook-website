using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Interface
{
    public interface IDBGetAllReviews
    {
        public List<Review> GetAllReviews();
        public Review GetReview(int id);
        public List<Review> GetReviewsPage(string location);
        public List<Review> GetReviewsPerson(int userID);
    }
}
