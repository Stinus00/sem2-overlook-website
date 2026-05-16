using DatabaseInsertLibrary;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RanksLibrary.Heroes;
using System.Data.Common;
using PlayerDataLibrary.Hero_Data;
using System.Data;

namespace DatabaseGetLibrary.Heroes
{
    public class DBGetAllHeroes
    {
        public List<HeroDetails> GetAllHeroes()
        {
            string con = DBString.connString;
            HeroDetails matchingHero;
            List<HeroDetails> heroes = new List<HeroDetails>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                myConnection.Open();
                string oString = $"SELECT [key]" +
                    $",[name]" +
                    $",[description]" +
                    $",[portrait]" +
                    $",[role]" +
                    $",[location]" +
                    $",[dateChanged] " +
                    $"FROM [dbi530385].[dbo].[HeroInfo]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingHero = new HeroDetails(
                            oReader["key"].ToString(),
                            oReader["name"].ToString(),
                            oReader["description"].ToString(),
                            oReader["portrait"].ToString(),
                            oReader["role"].ToString(),
                            oReader["location"].ToString());
                            //GetHitpoints(key, myConnection),
                            //GetAbilities(key, myConnection),
                            //GetStory(key, myConnection));

                        heroes.Add(matchingHero);
                    }
                    myConnection.Close();
                }
            }
            return heroes;
        }
        
        public DateTime GetDateChanged()
        {
            string con = DBString.connString;
            DateTime date = DateTime.Now;

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT" +
                    $"[dateChanged] " +
                    $"FROM [dbi530385].[dbo].[HeroInfo]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        return Convert.ToDateTime(oReader["dateChanged"]);
                    }
                    myConnection.Close();
                }
            }
            return date;
        }

        public List<string[]> GetAllHeroesDateTime()
        {
            string con = DBString.connString;

            List<string[]> strings = new List<string[]>();

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT" +
                    $"[key] " +
                    $",[dateChanged] " +
                    $",[role] " +
                    $",[description] " +
                    $"FROM [dbi530385].[dbo].[HeroInfo]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        string[] heroArray = new string[4];
                        heroArray[0] = oReader["key"].ToString();
                        heroArray[1] = oReader["dateChanged"].ToString();
                        heroArray[2] = oReader["role"].ToString();
                        heroArray[3] = oReader["description"].ToString();

                        strings.Add(heroArray);
                    }
                    myConnection.Close();
                }
            }
            return strings;
        }

        public HeroDetails GetHero(string key)
        {
            string con = DBString.connString;
            HeroDetails matchingHero;

            key = key.Replace('_', '-');

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                myConnection.Open();
                string oString = $"SELECT" +
                    $" [name]" +
                    $",[description]" +
                    $",[portrait]" +
                    $",[role]" +
                    $",[location]" +
                    $",[dateChanged] " +
                    $"FROM [dbi530385].[dbo].[HeroInfo] " +
                    $"WHERE [HeroInfo].[key] = @key";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingHero = new HeroDetails(
                            oReader["name"].ToString(),
                            oReader["description"].ToString(),
                            oReader["portrait"].ToString(),
                            oReader["role"].ToString(),
                            oReader["location"].ToString(),
                            GetHitpoints(key, myConnection),
                            GetAbilities(key, myConnection),
                            GetStory(key, myConnection));

                        return matchingHero;
                    }
                    myConnection.Close();
                }
            }
            return null;
        }
        private Hitpoints GetHitpoints(string key, SqlConnection con)
        {
            string oString = "SELECT TOP (1000) [heroKey]" +
                ",[armor]" +
                ",[shields]" +
                ",[health]" +
                ",[total]" +
                "FROM [dbi530385].[dbo].[HeroInfoHitpoints]" +
                $"WHERE [heroKey] = @key";
            SqlCommand oCmd = new SqlCommand(oString, con);
            oCmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
            using (SqlDataReader oReader = oCmd.ExecuteReader())
            {
                while (oReader.Read())
                {
                    return new Hitpoints(
                            Convert.ToDouble(oReader["armor"]),
                            Convert.ToDouble(oReader["shields"]),
                            Convert.ToDouble(oReader["health"]),
                            Convert.ToDouble(oReader["total"])
                        );
                }
            }
            return null;
        }
        private List<Ability> GetAbilities(string key, SqlConnection con)
        {
            Ability matchingAbility;
            List<Ability> abilities = new List<Ability>();
            string oString = $"SELECT [HeroInfoAbility].[heroKey]" +
                $",[HeroInfoAbility].[abilityID]" +
                $",[name]" +
                $",[description]" +
                $",[icon]" +
                $",[thumbnail] " +
                $",[mp4] " +
                $",[webm] " +
                $"FROM [dbi530385].[dbo].[HeroInfoAbility] " +
                $"LEFT JOIN dbo.HeroInfoAbilityVideo " +
                $"ON HeroInfoAbility.abilityID = HeroInfoAbilityVideo.abilityID " +
                $"LEFT JOIN dbo.HeroInfoAbilityVideoVidURL " +
                $"ON HeroInfoAbility.abilityID = HeroInfoAbilityVideoVidURL.abilityID " +
                $"WHERE [HeroInfoAbility].[heroKey] = @key";
            SqlCommand oCmd = new SqlCommand(oString, con);
            oCmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
            using (SqlDataReader oReader = oCmd.ExecuteReader())
            {
                while (oReader.Read())
                {
                    matchingAbility = new Ability(
                        oReader["name"].ToString(),
                        oReader["description"].ToString(),
                        oReader["icon"].ToString(),
                        oReader["thumbnail"].ToString(),
                        oReader["mp4"].ToString(),
                        oReader["webm"].ToString());

                    abilities.Add(matchingAbility);
                }
            }
            return abilities;
        }
        private Story GetStory(string key, SqlConnection con)
        {
            string oString = $"SELECT [HeroInfoStory].[heroKey]" +
                $",[HeroInfoStory].[storyID]" +
                $",[summary]" +
                $",[type]" +
                $",[link] " +
                $"FROM [dbi530385].[dbo].[HeroInfoStory] " +
                $"LEFT JOIN dbo.HeroInfoStoryMedia " +
                $"ON HeroInfoStory.storyID = HeroInfoStoryMedia.storyID " +
                $"WHERE [HeroInfoStory].[heroKey] = @key";
            SqlCommand oCmd = new SqlCommand(oString, con);
            oCmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
            using (SqlDataReader oReader = oCmd.ExecuteReader())
            {
                while (oReader.Read())
                {
                    return new Story(
                        oReader["summary"].ToString(),
                        oReader["type"].ToString(),
                        oReader["link"].ToString(),
                        GetChapters(key, con));
                }
            }
            return null;
        }
        private List<Chapter> GetChapters(string key, SqlConnection con)
        {
            Chapter matchingChapter;
            List<Chapter> chapters = new List<Chapter>();
            string oString = $"SELECT [heroKey]" +
                $",[title]" +
                $",[content]" +
                $",[picture] " +
                $"FROM [dbi530385].[dbo].[HeroInfoStoryChapter] " +
                $"WHERE [heroKey] = @key";
            SqlCommand oCmd = new SqlCommand(oString, con);
            oCmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
            using (SqlDataReader oReader = oCmd.ExecuteReader())
            {
                while (oReader.Read())
                {
                    matchingChapter = new Chapter(
                        oReader["title"].ToString(),
                        oReader["content"].ToString(),
                        oReader["picture"].ToString());

                    chapters.Add(matchingChapter);
                }
            }
            return chapters;
        }
    }
}
