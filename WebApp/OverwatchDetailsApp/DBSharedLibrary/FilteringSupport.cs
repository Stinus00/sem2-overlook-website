using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary
{
    public class FilteringSupport : ISortingClasses
    {
        public List<HeroDetails> filter(List<HeroDetails> heroDetails)
        {
            List<HeroDetails> newList = new List<HeroDetails>();
            foreach(HeroDetails hero in heroDetails)
            {
                if(hero.role == "support")
                    newList.Add(hero);
            }
            return newList;
        }
    }
}
