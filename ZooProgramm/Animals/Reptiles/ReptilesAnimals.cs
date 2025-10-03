using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals;

namespace ZooProgramm.Animals.Reptiles
{
    internal abstract class ReptilesAnimals : Animal
    {
        public bool IsVenomous { get; set; }         
        protected ReptilesAnimals(string name, double weight, string habitat,  bool isVenomous) : base(name, weight, habitat)
        {
            IsVenomous = isVenomous;
        }

        public void DescribeVenom()
        {
            if (IsVenomous)
            {
                Console.WriteLine($"The {Name} is venomous.");
            }
            else
            {
                Console.WriteLine($"The {Name} is not venomous.");
            }
        }
    }
}
