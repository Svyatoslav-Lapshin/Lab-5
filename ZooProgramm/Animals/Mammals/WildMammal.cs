using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Mammals
{
    internal abstract class WildMammal : MammalAnimals
    {

        public string HuntingStyle { get; set; }
        public WildMammal(string name, double weight, string habitat,  string diet, string huntingStyle) : base(name, weight, habitat,  diet)
        {
            HuntingStyle = huntingStyle;
        }

        public void ShowHuntingStyle()
        {
            Console.WriteLine($"{Name}'s hunting style is {HuntingStyle}.");
        }
    }
}
