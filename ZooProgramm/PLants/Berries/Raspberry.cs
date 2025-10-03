using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.PLants;

namespace ZooProgramm.PLants.Berries
{
    internal class Raspberry : Plant
    {
        public double Price { get; set; }
        public Raspberry(string name, string planType, bool isVenomous, bool canEat, double price) 
            : base(name, planType, isVenomous, canEat)
        {
            Price = price;
           
        }

        public override void InformationAbout()
        {
            if (IsVenomous)
            {

                Console.WriteLine($"{Name} is venomous be careful");
                return;

            }

            if (CanEat )
            {
                Console.WriteLine($"{Name} is {PlanType} and it's edible and very taste and price for this: {Price} ");
                return;
            }



        }
    }
}
