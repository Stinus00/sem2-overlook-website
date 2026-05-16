using System.Net;

namespace SharedLibrary.Models
{
    public class User
    {
        private int id;
        private string? username;
        private string? password;
        private string? email;
        private string? battleTag;
        //public User(int id, string username, string email)
        //{
        //    this.id = id;
        //    this.username = username;
        //    this.email = email;

        //}
        public User(int id, string username, string email, string battleTag = "none")
        {
            this.id = id;
            this.username = username;
            this.email = email;
            this.battleTag = battleTag;
        }

        public string[] GetInfo()
        {
            return [id.ToString()!, username!, email!, battleTag!];
        }

        public string GetEmail()
        {
            return email!;
        }

        public string GetName()
        {
            return username!;
        }

        public string GetBattleTag() 
        {
            return battleTag!;
        }

        public int GetID()
        {
            return id;
        }
    }
}
