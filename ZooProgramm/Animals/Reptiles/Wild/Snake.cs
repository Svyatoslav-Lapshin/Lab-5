using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals.Reptiles;

namespace ZooProgramm.Animals.Reptiles.Wild
{
    internal class Snake : WildReptile
    {

        public string PreferredClimate { get; set; }
        public Snake(string name, double weight, string habitat,  bool isVenomous, bool ifCanSwim, string preferredClimate) : base(name, weight, habitat,  isVenomous, ifCanSwim)
        {

            PreferredClimate = preferredClimate;
        }

        

        public void Habitats()
        {
            Console.WriteLine($"The {Name} prefers {PreferredClimate} climates.");
        }
        public override void MakeSound()
        {
            Console.WriteLine("Hiss");
        }
    }
}
