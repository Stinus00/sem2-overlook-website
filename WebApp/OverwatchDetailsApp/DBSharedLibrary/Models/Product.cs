using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public abstract class Product
    {
        private int id;
        private string name;
        private string description;
        private double price;
        private double discount;

        public Product(int ID, string name, string description, double price, double discount) 
        {
            this.id = ID;
            this.name = name;
            this.description = description;
            this.price = price;
            this.discount = discount;
        }

        public double GetPrice()
        {
            return price * discount;
        }

        public void AddDiscount(double discount)
        {
            this.discount = discount;
        }

        public virtual string[] GetInfo()
        {
            string[] productInfo =
            [
                id.ToString(),
                name,
                description,
                price.ToString("0.00"),
                discount.ToString("0.00%"),
                "null",
                "null",
            ];
            return productInfo;
        }
    }
}
