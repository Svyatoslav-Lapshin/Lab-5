using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Mammals
{
    internal abstract class DomesticMammal : MammalAnimals
    {

        public string OwnerName { get; set; }
        protected DomesticMammal(string name, double weight, string habitat,   string diet, string ownerName) : base(name, weight, habitat, diet)
        {
            OwnerName = ownerName;
        }


        public void ShowOwner()
        {
            Console.WriteLine($"{Name}'s owner is {OwnerName}.");
        }
    }
}
