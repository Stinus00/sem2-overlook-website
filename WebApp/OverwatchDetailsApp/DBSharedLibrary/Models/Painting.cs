using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public class Painting : Product
    {
        private SizeEnum size;

        public Painting(int ID, string name, string description, double price, double discount, string size) : base(ID, name, description, price, discount) 
        {
            Enum.TryParse(size, out this.size);
        }

        public string ChangeSize()
        {
            size = size.Next();
            return size.ToString();
        }

        public override string[] GetInfo()
        {
            string sizeString = size.ToString();

            TypeEnum typeEnum = TypeEnum.Poster;

            string[] info = base.GetInfo();
            info[5] = typeEnum.ToString();
            info[6] = sizeString;
            return info;
        }
    }
}
