using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagersLibrary
{
    public class GroupManager
    {
        private IDBGroups groups;

        public GroupManager( IDBGroups groups ) { this.groups = groups; }
        public void InsertGroup(string name)
        {
            groups.InsertGroup(name);
        }
        public void DeleteGroup(int id)
        {
            groups.DeleteGroup(id);
        }
        public List<Groups> GetAllGroups()
        {
            return groups.GetAllGroups();
        }
        public void AddUserToGroup(int uID, int gID)
        {
            groups.AddUserToGroup(uID, gID);
        }

        public List<User> GetUsersInGroup(int v)
        {
            return groups.GetUsersInGroup(v);
        }
    }
}
