using ManagersLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using UsersLibrary;

namespace OverwatchDetailsApp.Pages
{
    public class AccountReviewsModel : PageModel
    {
        private string? email;


        private ReviewManager reviewManager;
        private UserManager userManager;

        public AccountReviewsModel(
                                IDBInsertReview insertReview, IDBGetAllReviews getAllReviews,
                                IDBChangeUserData dBChangeUserData, IDBGetUserData getUserData)
        {
            this.reviewManager = new ReviewManager(insertReview, getAllReviews);
            this.userManager = new UserManager(dBChangeUserData, getUserData);
        }

        public IActionResult? OnGet()
        {
            email = HttpContext.Session.GetString("email")!;
            if (email == null)
            {
                return new RedirectToPageResult("/Login");
            }
            return null;
        }

        public List<Review> GetReviews()
        {
            email = HttpContext.Session.GetString("email")!;
            int id = userManager.GetUserByEmail(email).GetID();
            return reviewManager.GetReviewsPerson(id);
        }

        public void OnPostRemoveReview(int id)
        {
            reviewManager.RemoveReview(id);
        }

        public string GetBattleTag()
        {
            email = HttpContext.Session.GetString("email");
            User user = userManager!.GetUserByEmail(email!);
            return user.GetBattleTag();
        }
    }
}
