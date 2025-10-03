using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Mammals.Domestic
{
    internal class Bulldog : Dog
    {

        public int SnoreLevel { get; set; }
      
        public Bulldog(string name, double weight, string habitat,  string diet, string ownerName, string size, int snoreLevel) : base(name, weight, habitat,  diet, ownerName, size)
        {
            SnoreLevel = snoreLevel;
        }
       

        public void Snore()
        {
            Console.WriteLine($"{Name} the bulldog snores at level {SnoreLevel}.");
        }

        public override void MakeSound()
        {
            Console.WriteLine("Woof Woof");
        }
    }
}
