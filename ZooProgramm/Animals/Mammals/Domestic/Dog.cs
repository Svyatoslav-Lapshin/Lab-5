using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals.Mammals;

namespace ZooProgramm.Animals.Mammals.Domestic
{
    internal class Dog : DomesticMammal

    {
        public string Size { get; set; }

   
        public Dog(string name, double weight, string habitat,  string diet,string ownerName, string size) 
            : base(name, weight, habitat,  diet, ownerName)
        {
            Size = size;
        }

        public void Fetch()
        {
            Console.WriteLine($"{Name} which is {Size} fetch the ball");

        }

        public override void MakeSound()
        {
            Console.WriteLine("Vof Vof");
        }
    }

}
