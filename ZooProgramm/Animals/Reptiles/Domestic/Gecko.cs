using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals.Reptiles;

namespace ZooProgramm.Animals.Reptiles.Domestic
{
    internal class Gecko : DomesticReptile
    {
        public   string Pattern { get; set; }
        public Gecko(string name, double weight, string habitat,  bool isVenomous, string favoriteFood, string pattern) 
            : base(name, weight, habitat,isVenomous, favoriteFood)
        {
            Pattern = pattern;
        }


        public override void MakeSound()
        {
            Console.WriteLine("Chirp Chirp");
        }
    }
}
    