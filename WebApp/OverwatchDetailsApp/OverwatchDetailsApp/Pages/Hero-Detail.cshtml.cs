using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;
using Newtonsoft.Json;
using System;
using System.Net;
using RanksLibrary;
using RanksLibrary.Heroes;
using PlayerDataLibrary;
using PlayerDataLibrary.Hero_Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;
using ManagersLibrary;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using UsersLibrary;


namespace OverwatchDetailsApp.Pages
{
    public class HeroDetailModel : PageModel
    {
        [BindProperty]
        public string? Title {  get; set; }

        [BindProperty]
        public string? Description { get; set; }

        public string? ErrorCode { get; set; }

        private readonly ILogger<HeroDetailModel> _logger;
        private HeroManager heroManager;
        private ReviewManager reviewManager;
        private UserManager userManager;

        public HeroDetailModel(ILogger<HeroDetailModel> logger, 
                                IDBInsertHeroInfo insertHeroInfo, IDBGetAllHeroes getAllHeroes,
                                IDBInsertReview insertReview, IDBGetAllReviews getAllReviews,
                                IDBChangeUserData dBChangeUserData, IDBGetUserData getUserData)
        {
            _logger = logger;
            this.heroManager = new HeroManager(insertHeroInfo, getAllHeroes);
            this.reviewManager = new ReviewManager(insertReview, getAllReviews);
            this.userManager = new UserManager(dBChangeUserData, getUserData);
        }

        public void OnGet()
        {

        }

        public HeroDetails GetDataFromLink()
        {
            string key = HttpContext.Request.Query["key"].ToString();
            return heroManager.GetHero(key);
        }

        public List<Review> GetReviewsList()
        {
            return reviewManager.GetReviewsPage(HttpContext.Request.Query["key"].ToString());
        }

        public string GetKey()
        {
            return HttpContext.Request.Query["key"].ToString();
        }

        public string? GetUserName()
        {
            string? email = HttpContext.Session.GetString("email");
            if (email != null)
            {
                User user = userManager.GetUserByEmail(email);
                return user.GetName();
            }
            return null;
        }

        public void OnPostRemoveReview(int id)
        {
            reviewManager.RemoveReview(id);
        }

        public void OnPostAddReview()
        {
            string key = HttpContext.Request.Query["key"].ToString();
            string? email = HttpContext.Session.GetString("email");
            try
            {
                if (email != null)
                {
                    if (!string.IsNullOrEmpty(Description) && !string.IsNullOrEmpty(Title))
                    {
                        reviewManager.AddReview(Title, Description, userManager.GetUserByEmail(email).GetID(), key);
                    }
                    else
                    {
                        throw new ArgumentException("Please fill in all fields.");
                    }
                }
                else
                {
                    throw new ArgumentException("You're not logged in. \n Login to post a Review.");
                }
            }
            catch (ArgumentException ex)
            {
                ErrorCode = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorCode = ex.Message;
            }
        }
    }
}
