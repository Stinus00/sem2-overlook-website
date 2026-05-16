using RanksLibrary.Heroes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Interface
{
    public interface ISortingClasses
    {
        public List<HeroDetails> filter(List<HeroDetails> heroDetails);
    }
}
