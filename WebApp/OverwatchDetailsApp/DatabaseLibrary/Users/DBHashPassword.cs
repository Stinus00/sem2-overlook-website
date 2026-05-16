using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseInsertLibrary.Users
{
    public class DBHashPassword
    {
        public string GenerateSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            return Convert.ToBase64String(salt);
        }

        public string Hashing(string password, string salt)
        {
            using (MD5 md5 = MD5.Create())
            {
                string combined = salt + password;
                byte[] bytes = Encoding.ASCII.GetBytes(combined);
                byte[] tmpHash = md5.ComputeHash(bytes);
                string hashedPsw = Convert.ToHexString(tmpHash);

                return hashedPsw;
            }
        }
    }
}
