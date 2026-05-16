using DatabaseAccessLayers.Reviews;
using DatabaseAccessLayers.Users;
using DatabaseInsertLibrary.Heroes;
using DatabaseInsertLibrary.PlayerData;
using DatabaseInsertLibrary.Products;
using DatabaseInsertLibrary.Users;
using SharedLibrary.Interface;
using WinFormsApp;

namespace OverwatchAdminApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Application.Run(new CRUD(
                new DBGetAllProducts(), new DBInsertProduct(),
                new DBGetUserData(), new DBChangeUserData(),
                new DBGetAllHeroes(), new DBInsertHeroInfo(),
                new DBGetAllReviews(), new DBInsertReview(),
                new DBGroups()
                )
            );
        }
    }
}