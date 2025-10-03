using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals;

namespace ZooProgramm.Animals.Mammals
{
    internal abstract class MammalAnimals : Animal
    {
        public string Diet { get; set; }
        protected MammalAnimals(string name, double weight, string habitat, string diet)
            : base(name, weight, habitat)
        {
            Diet = diet;
        }

        public void DescribeDiet()
        {
            Console.WriteLine($"{Name} has a {Diet} diet.");
        }
    }
}
