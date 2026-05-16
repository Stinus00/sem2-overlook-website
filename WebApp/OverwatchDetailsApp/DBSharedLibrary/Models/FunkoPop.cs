using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public class FunkoPop : Product
    {
        public FunkoPop(int ID, string name, string description, double price, double discount) : base(ID, name, description, price, discount) { }

        public override string[] GetInfo()
        {
            TypeEnum typeEnum = TypeEnum.FunkoPop;

            string[] info = base.GetInfo();

            info[5] = typeEnum.ToString();
            return info;
        }
    }
}
