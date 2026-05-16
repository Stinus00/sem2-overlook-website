using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary
{
    public class FilteringAll : ISortingClasses
    {
        public List<HeroDetails> filter(List<HeroDetails> heroDetails)
        {
            return heroDetails;
        }
    }
}
