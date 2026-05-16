using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLibrary.Models;
using SharedLibrary.Interface;
using DatabaseInsertLibrary.Users;
using DatabaseGetLibrary.Users;

namespace UsersLibrary
{
    public class UserManager : IManageUser
    {
        DBInsertUser insertUser = new DBInsertUser();
        DBChangeData dBChangeData = new DBChangeData();
        DBDeleteUser deleteUser = new DBDeleteUser();
        DBGetUser getUser = new DBGetUser();
        DBGetAllUsers getAllUsers = new DBGetAllUsers();
        DBAddBattleTag addBattleTag = new DBAddBattleTag();
        public void RegisterUser(string username, string password, string email)
        {
            insertUser.InsertUser(username, password, email);
        }
        public void EditUser(string uname, string email, string oldemail)
        {
            dBChangeData.EditUser(uname, email, oldemail);
        }
        public void DeleteUser(string email)
        {
            deleteUser.DeleteUser(email);
        }

        public void LoginUser(string email, string password)
        {

        }

        public User GetUserByEmail(string email)
        {
            return getUser.GetUserByEmail(email);
        }

        public User GetUserByEmail(string email, string password)
        {
            return getUser.GetUserByEmail(email, password);
        }

        public List<User> GetUsers()
        {
            return getAllUsers.GetAllUsers();
        }

        public void AddBattleTag(string email, string battleTag)
        {
            addBattleTag.AddBattleTag(email, battleTag);
        }
    }
}
