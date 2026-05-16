using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UsersLibrary;

namespace ManagersLibrary
{
    public class ReviewManager
    {
        private IDBInsertReview DBInsertReview;
        private IDBGetAllReviews DBGetAllReviews;

        public ReviewManager(IDBInsertReview insertReview, IDBGetAllReviews getAllReviews)
        {
            DBInsertReview = insertReview;
            DBGetAllReviews = getAllReviews;
        }

        public void AddReview(string Title, string Description, int UserID, string Location)
        {
            DBInsertReview.AddReview(Title, Description, UserID, Location);
        }

        public void EditReview(int id, string Title, string Description, int UserID, string Location)
        {
            DBInsertReview.EditReview(id, Title, Description, UserID, Location);
        }
        
        public void RemoveReview(int id)
        {
            DBInsertReview.RemoveReview(id);
        }

        public List<Review> GetAllReviews()
        {
            return DBGetAllReviews.GetAllReviews();
        }
        public List<Review> GetReviewsPage(string location)
        {
            return DBGetAllReviews.GetReviewsPage(location);
        }
        public List<Review> GetReviewsPerson(int userID)
        {
            return DBGetAllReviews.GetReviewsPerson(userID);
        }
    }
}
