using RanksLibrary.Heroes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBGetAllHeroes
    {
        public List<HeroDetails> GetAllHeroes();
        public DateTime? GetDateChanged();
        public List<string[]> GetAllHeroesDateTime();
        public HeroDetails? GetHero(string key);
    }
}
