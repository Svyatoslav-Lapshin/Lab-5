using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Reptiles
{
    internal abstract class WildReptile : ReptilesAnimals
    {
        public bool IfCanSwim { get; set; }
        public WildReptile(string name, double weight, string habitat,  bool isVenomous, bool ifCanSwim) : base(name, weight, habitat,  isVenomous)
        {

            IfCanSwim = ifCanSwim; 
        }

        public void ShowIfCanSwim()
        {
            if (IfCanSwim)
            {
                Console.WriteLine($"{Name} can swim.");
            }
            else
            {
                Console.WriteLine($"{Name} can't swim.");
            }
        }
    }
}
