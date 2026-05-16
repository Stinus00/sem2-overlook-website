using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SharedLibrary.Interface
{
    public interface IDBGroups
    {
        public List<Groups> GetAllGroups();
        public void InsertGroup(string name);
        public void DeleteGroup(int groupID);
        public void AddUserToGroup(int userID, int groupID);
        public List<User> GetUsersInGroup(int v);
    }
}
