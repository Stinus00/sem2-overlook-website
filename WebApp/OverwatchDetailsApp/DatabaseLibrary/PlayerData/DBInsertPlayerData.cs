using RanksLibrary.Heroes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using PlayerDataLibrary.Hero_Data;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Drawing;
using SharedLibrary.Interface;

namespace DatabaseInsertLibrary.PlayerData
{
    public class DBInsertPlayerData : IDBInsertPlayerData
    {
        string connString = DBString.connString;
        public void InsertPlayerData(string battleTag, HeroStat hero)
        {
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                string sql =
                    $"INSERT INTO dbo.HeroData ([battleTag], [heroName], [heroWins], [heroGamesPlayed], [heroTimePlayed], [dateChanged]) VALUES (@battleTag, @name, @wins, @gamesPlayed, @timePlayed, @dateChanged)";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@battleTag", SqlDbType.VarChar).Value = battleTag;
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = hero.name;
                    cmd.Parameters.Add("@wins", SqlDbType.Int).Value = hero.games_won;
                    cmd.Parameters.Add("@gamesPlayed", SqlDbType.Int).Value = hero.games_played;
                    cmd.Parameters.Add("@timePlayed", SqlDbType.Int).Value = hero.time_played;
                    cmd.Parameters.Add("@dateChanged", SqlDbType.DateTime).Value = DateTime.Now;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }

                connection.Close();
            }
        }

        public void UpdatePlayerData(string battleTag, HeroStat hero)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                myConnection.Open();
                string sql = "UPDATE dbi530385.dbo.HeroData SET [heroWins] = @wins, [heroGamesPlayed] = @gamesPlayed, [heroTimePlayed] = @timePlayed, [dateChanged] = @dateChanged WHERE [heroName] = @name AND [battleTag] = @battleTag";
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@battleTag", SqlDbType.VarChar).Value = battleTag;
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = hero.name;

                    cmd.Parameters.Add("@wins", SqlDbType.Int).Value = hero.games_won;
                    cmd.Parameters.Add("@gamesPlayed", SqlDbType.Int).Value = hero.games_played;
                    cmd.Parameters.Add("@timePlayed", SqlDbType.Int).Value = hero.time_played;
                    cmd.Parameters.Add("@dateChanged", SqlDbType.DateTime).Value = DateTime.Now;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }
    }
}
