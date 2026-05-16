using ManagersLibrary;
using Moq;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using SharedLibrary.Models;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTReviewManager
    {
        private Mock<IDBGetAllReviews>? mockGetAllReviews;
        private Mock<IDBInsertReview>? mockInsertReview;
        private ReviewManager? reviewManager;
        [TestInitialize]
        public void Setup()
        {
            mockGetAllReviews = new Mock<IDBGetAllReviews>();
            mockInsertReview = new Mock<IDBInsertReview>();

            List<Review> reviews = new List<Review> { new Review(1, "Ana", "This is ana", "Stinus", 1, "here", Convert.ToDateTime("06/06/2024")) };
            mockGetAllReviews.Setup(repo => repo.GetAllReviews()).Returns(reviews);
            
            List<Review> reviewsPerson = new List<Review> { new Review(1, "Ana", "This is ana", "Stinus", 1, "here", Convert.ToDateTime("06/06/2024")) };
            mockGetAllReviews.Setup(repo => repo.GetReviewsPerson(1)).Returns(reviews);
            
            List<Review> reviewsPage = new List<Review> { new Review(1, "Ana", "This is ana", "Stinus", 1, "here", Convert.ToDateTime("06/06/2024")) };
            mockGetAllReviews.Setup(repo => repo.GetReviewsPage("here")).Returns(reviews);

            reviewManager = new ReviewManager(mockInsertReview.Object, mockGetAllReviews.Object);
        }

        [TestMethod]
        public void TestGetAllReviews()
        {
            int id = 1;
            string title = "Ana";
            string desc = "This is ana";
            string postedBy = "Stinus";
            int postedByID = 1;
            string location = "here";
            DateTime date = Convert.ToDateTime("06/06/2024");

            List<Review> expected = new List<Review> { new Review(id, title, desc, postedBy, postedByID, location, date) };

            List<Review> actual = reviewManager!.GetReviewsPerson(postedByID);

            for (int i = 0; i < expected[0].GetInfo().Length; i++)
            {
                Assert.AreEqual(expected[0].GetInfo()[i], actual[0].GetInfo()[i], "Heromanager doesn't return the same HeroDetailsList");
            }
        }

        [TestMethod]
        public void TestGetReviewsPerson()
        {
            int id = 1;
            string title = "Ana";
            string desc = "This is ana";
            string postedBy = "Stinus";
            int postedByID = 1;
            string location = "here";
            DateTime date = Convert.ToDateTime("06/06/2024");

            List<Review> expected = new List<Review> { new Review(id, title, desc, postedBy, postedByID, location, date) };

            List<Review> actual = reviewManager!.GetReviewsPage(location);

            for (int i = 0; i < expected[0].GetInfo().Length; i++)
            {
                Assert.AreEqual(expected[0].GetInfo()[i], actual[0].GetInfo()[i], "Heromanager doesn't return the same HeroDetailsList");
            }
        }

        [TestMethod]
        public void TestGetReviewsPage()
        {
            int id = 1;
            string title = "Ana";
            string desc = "This is ana";
            string postedBy = "Stinus";
            int postedByID = 1;
            string location = "here";
            DateTime date = Convert.ToDateTime("06/06/2024");

            List<Review> expected = new List<Review> { new Review(id, title, desc, postedBy, postedByID, location, date) };

            List<Review> actual = reviewManager!.GetAllReviews();

            for (int i = 0; i < expected[0].GetInfo().Length; i++)
            {
                Assert.AreEqual(expected[0].GetInfo()[i], actual[0].GetInfo()[i], "Heromanager doesn't return the same HeroDetailsList");
            }
        }
    }
}
