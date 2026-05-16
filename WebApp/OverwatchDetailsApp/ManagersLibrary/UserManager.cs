using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLibrary.Models;
using SharedLibrary.Interface;
using DatabaseInsertLibrary.Users;
using DatabaseInsertLibrary.PlayerData;

namespace UsersLibrary
{
    public class UserManager
    {
        private IDBChangeUserData dBChangeData;
        private IDBGetUserData getUser;

        public UserManager(IDBChangeUserData changeUserData, IDBGetUserData getUserData) 
        { 
            dBChangeData = changeUserData;
            getUser = getUserData;
        }

        public void RegisterUser(string username, string password, string email)
        {
            dBChangeData.InsertUser(username, password, email);
        }
        public void EditUser(string uname, string email, string? oldemail)
        {
            dBChangeData.EditUser(uname, email, oldemail!);
        }
        public void DeleteUser(string email)
        {
            dBChangeData.DeleteUser(email);
        }

        public User GetUserByEmail(string email)
        {
            return getUser.GetUserByEmail(email)!;
        }

        public User GetUserByEmail(string email, string password)
        {
            return getUser.GetUserByEmail(email, password)!;
        }

        public List<User> GetUsers()
        {
            return getUser.GetAllUsers();
        }
        public TempFileContent? GetUserPFP(string email)
        {
            return getUser.GetUserPFP(email);
        }

        public void AddBattleTag(string email, string battleTag)
        {
            dBChangeData.AddBattleTag(email, battleTag);
        }

        public void AddPFP(MemoryStream ms, string email, string name, string contentType)
        {
            dBChangeData.AddProfilePicture(ms, email, name, contentType);
        }

        public void ChangeUserEmail(string email, string password, string newemail)
        {
            dBChangeData.ChangeEmail(email, password, newemail);
        }

        public void ChangeUserPassword(string email, string password, string newpassword)
        {
            dBChangeData.ChangePassword(email, password, newpassword);
        }

        public void ChangeUserPFP(MemoryStream ms, string email, string name, string contentType)
        {
            dBChangeData.ChangeProfilePicture(ms, email, name, contentType);
        }

        public TempFileContent GetDefaultPFP()
        {
            return getUser.GetDefaultPFP()!;
        }

        public List<Groups> GetGroupsInUser(int v)
        {
            return getUser.GetGroups(v);
        }

        public bool CheckBattleTag(string battleTag)
        {
            return getUser.GetPlayerDataBattletag(battleTag);
        }
    }
}
