using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBGetUserData
    {
        public User? GetUserByEmail(string email);

        public User? GetUserByEmail(string email, string password);

        public List<User> GetAllUsers();

        public TempFileContent? GetUserPFP(string email);
        public TempFileContent? GetDefaultPFP();
        public List<Groups> GetGroups(int v);
        public bool GetPlayerDataBattletag(string battleTag);
    }
}
