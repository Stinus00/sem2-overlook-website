using RanksLibrary.Heroes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Interface
{
    public interface IDBInsertHeroInfo
    {
        public void InsertHero(string key, HeroDetails hero);
        public void DeleteHeroes();
    }
}
