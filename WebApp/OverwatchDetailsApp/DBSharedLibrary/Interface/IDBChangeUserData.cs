using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBChangeUserData
    {
        public void InsertUser(string username, string password, string email);

        public void ChangeEmail(string email, string password, string newemail);
        public void ChangePassword(string email, string password, string newpassword);

        public void EditUser(string uname, string email, string oldeemail);

        public void DeleteUser(string email);

        public void AddBattleTag(string email, string battleTag);

        public void AddProfilePicture(MemoryStream ms, string email, string name, string contentType);

        public void ChangeProfilePicture(MemoryStream ms, string email, string name, string contentType);
    }
}
