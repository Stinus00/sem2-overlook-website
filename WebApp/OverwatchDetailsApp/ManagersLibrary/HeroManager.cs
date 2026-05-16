using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Heroes;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ManagersLibrary
{
    public class HeroManager
    {
        private IDBInsertHeroInfo DBInsertHeroInfo;
        private IDBGetAllHeroes DBGetAllHeroes;

        public HeroManager(IDBInsertHeroInfo dBInsertHeroInfo, IDBGetAllHeroes dBGetAllHeroes)
        {
            DBInsertHeroInfo = dBInsertHeroInfo;
            DBGetAllHeroes = dBGetAllHeroes;
        }

        public void InsertHero(string key, HeroDetails hero)
        {
            DBInsertHeroInfo.InsertHero(key, hero);
        }
        public void DeleteHero()
        {
            DBInsertHeroInfo.DeleteHeroes();
        }

        public List<HeroDetails> GetAllHeroes()
        {
            return DBGetAllHeroes.GetAllHeroes();
        }

        public bool GetDateChanged(int days)
        {
            return DBGetAllHeroes.GetDateChanged() < DateTime.Now.AddDays(days);
        }

        public HeroDetails GetHero(string key)
        {
            return DBGetAllHeroes.GetHero(key)!;
        }
    }
}
