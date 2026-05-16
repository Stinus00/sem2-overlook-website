using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlayerDataLibrary.Hero_Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBInsertPlayerData
    {
        public void InsertPlayerData(string battleTag, HeroStat hero);

        public void UpdatePlayerData(string battleTag, HeroStat hero);
    }
}
