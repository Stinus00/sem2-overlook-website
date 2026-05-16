using DatabaseInsertLibrary.Users;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RanksLibrary.Heroes;
using ClassesLibrary;
using SharedLibrary.Interface;

namespace DatabaseInsertLibrary.Heroes
{
    public class DBInsertHeroInfo : IDBInsertHeroInfo
    {
        string connString = DBString.connString;

        public void InsertHero(string key, HeroDetails hero)
        {
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                string sql =
                    $"INSERT INTO dbo.HeroInfo ([key], [name], [description], [portrait], [role], [location], [dateChanged]) VALUES (@key, @name, @description, @portrait, @role, @location, @dateChanged)";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = hero.name;
                    cmd.Parameters.Add("@description", SqlDbType.VarChar).Value = hero.description;
                    cmd.Parameters.Add("@portrait", SqlDbType.VarChar).Value = hero.portrait;
                    cmd.Parameters.Add("@role", SqlDbType.VarChar).Value = hero.role;
                    cmd.Parameters.Add("@location", SqlDbType.VarChar).Value = hero.location;
                    cmd.Parameters.Add("@dateChanged", SqlDbType.DateTime).Value = DateTime.Now;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }

                AddAbilities(key, hero, connection);
                AddHitpoints(key, hero, connection);
                AddStory(key, hero, connection);

                connection.Close();
            }
        }

        public void DeleteHeroes()
        {
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                string sql =
                $"DBCC CHECKIDENT (HeroInfoAbility, RESEED, 0) " +
                $"DBCC CHECKIDENT (HeroInfoStory, RESEED, 0) " +
                $"DELETE FROM dbo.HeroInfoAbilityVideoVidURL " +
                $"DELETE FROM dbo.HeroInfoAbilityVideo " +
                $"DELETE FROM dbo.HeroInfoAbility " +
                $"DELETE FROM dbo.HeroInfoHitpoints " +
                $"DELETE FROM dbo.HeroInfoStoryChapter " +
                $"DELETE FROM dbo.HeroInfoStoryMedia " +
                $"DELETE FROM dbo.HeroInfoStory " +
                $"DELETE FROM dbo.HeroInfo";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }
        private void AddAbilities(string key, HeroDetails hero, SqlConnection connection)
        {
            string sql = "INSERT INTO dbo.HeroInfoAbility ([heroKey],[name],[description],[icon]) VALUES (@key, @name, @description, @icon)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                for (int i = 0; i < hero.abilities!.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = hero.abilities[i].name;
                    cmd.Parameters.Add("@description", SqlDbType.VarChar).Value = hero.abilities[i].description;
                    cmd.Parameters.Add("@icon", SqlDbType.VarChar).Value = hero.abilities[i].icon;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
            }

            int matchingability;
            List<int> abilities = new List<int>();
            string oString = "SELECT [abilityID] FROM [dbi530385].[dbo].[HeroInfoAbility] WHERE [heroKey] = @key";
            using (SqlCommand oCmd = new SqlCommand(oString, connection))
            {
                oCmd.Parameters.AddWithValue("@key", key);
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingability = Convert.ToInt32(oReader["abilityID"].ToString());
                        abilities.Add(matchingability);
                    }
                }
            }

            sql = "INSERT INTO dbo.HeroInfoAbilityVideo ([heroKey],[abilityID],[thumbnail]) VALUES (@key, @abilityID, @thumbnail)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                for (int i = 0; i < hero.abilities.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                    cmd.Parameters.Add("@abilityID", SqlDbType.Int).Value = abilities[i];
                    cmd.Parameters.Add("@thumbnail", SqlDbType.VarChar).Value = hero.abilities[i].video.thumbnail;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
            }

            sql = "INSERT INTO dbo.HeroInfoAbilityVideoVidURL ([heroKey],[abilityID],[mp4],[webm]) VALUES (@key, @abilityID, @mp4, @webm)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                for (int i = 0; i < hero.abilities.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                    cmd.Parameters.Add("@abilityID", SqlDbType.Int).Value = abilities[i];
                    if (hero.abilities[i].video.url.mp4 != null)
                    {
                        cmd.Parameters.Add("@mp4", SqlDbType.VarChar).Value = hero.abilities[i].video.url.mp4;
                    }
                    else
                    {
                        cmd.Parameters.Add("@mp4", SqlDbType.VarChar).Value = DBNull.Value;
                    }
                    if (hero.abilities[i].video.url.webm != null)
                    {
                        cmd.Parameters.Add("@webm", SqlDbType.VarChar).Value = hero.abilities[i].video.url.webm;
                    }
                    else
                    {
                        cmd.Parameters.Add("@webm", SqlDbType.VarChar).Value = DBNull.Value;
                    }
                    int rowsAdded = cmd.ExecuteNonQuery();
                }
            }
        }
        private void AddHitpoints(string key, HeroDetails hero, SqlConnection connection)
        {
            string sql = "INSERT INTO dbo.HeroInfoHitpoints ([heroKey], [armor], [shields], [health], [total]) VALUES (@key, @armor, @shields, @health, @total)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                cmd.Parameters.Add("@armor", SqlDbType.Float).Value = hero.hitpoints!.armor;
                cmd.Parameters.Add("@shields", SqlDbType.Float).Value = hero.hitpoints.shields;
                cmd.Parameters.Add("@health", SqlDbType.Float).Value = hero.hitpoints.health;
                cmd.Parameters.Add("@total", SqlDbType.Float).Value = hero.hitpoints.total;

                int rowsAdded = cmd.ExecuteNonQuery();
            }
        }
        private void AddStory(string key, HeroDetails hero, SqlConnection connection)
        {
            string sql = "INSERT INTO dbo.HeroInfoStory ([heroKey], [summary]) VALUES (@key, @summary)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                cmd.Parameters.Add("@summary", SqlDbType.VarChar).Value = hero.story!.summary;

                int rowsAdded = cmd.ExecuteNonQuery();
            }

            int matchingstory = 0;
            string oString = "SELECT [storyID] FROM [dbi530385].[dbo].[HeroInfoStory] WHERE [heroKey] = @key";
            using (SqlCommand oCmd = new SqlCommand(oString, connection))
            {
                oCmd.Parameters.AddWithValue("@key", key);
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingstory = Convert.ToInt32(oReader["storyID"].ToString());
                        break;
                    }
                }
            }

            sql = "INSERT INTO dbo.HeroInfoStoryChapter ([heroKey], [title], [content], [picture], [storyID]) VALUES (@key, @title, @content, @picture, @storyID)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                for (int i = 0; i < hero.story.chapters.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                    cmd.Parameters.Add("@title", SqlDbType.VarChar).Value = hero.story.chapters[i].title;
                    cmd.Parameters.Add("@content", SqlDbType.VarChar).Value = hero.story.chapters[i].content;
                    cmd.Parameters.Add("@picture", SqlDbType.VarChar).Value = hero.story.chapters[i].picture;
                    cmd.Parameters.Add("@storyID", SqlDbType.Int).Value = matchingstory;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
            }

            sql = "INSERT INTO dbo.HeroInfoStoryMedia ([heroKey], [type], [link], [storyID]) VALUES (@key, @type, @link, @storyID)";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@key", SqlDbType.VarChar).Value = key;
                if (hero.story.media != null)
                {
                    cmd.Parameters.Add("@type", SqlDbType.VarChar).Value = hero.story.media.type;
                    cmd.Parameters.Add("@link", SqlDbType.VarChar).Value = hero.story.media.link;
                }
                else
                {
                    cmd.Parameters.Add("@type", SqlDbType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("@link", SqlDbType.VarChar).Value = DBNull.Value;
                }

                cmd.Parameters.Add("@storyID", SqlDbType.Int).Value = matchingstory;

                int rowsAdded = cmd.ExecuteNonQuery();
            }
        }
    }
}
