using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Mammals.Domestic
{
    internal class Chihuahua : Dog
    {

        public bool CanSeat { get; set; }
        private Random random = new Random();

        public Chihuahua(string name, double weight, string habitat,  string diet, string ownerName, string size, bool? canSeat=null) 
            : base(name, weight, habitat, diet, ownerName, size)
        {
            CanSeat = canSeat ?? (random.Next(0, 2) == 0);
        }



        public void Seat()
        {
            if (CanSeat)
            {
                Console.WriteLine($"{Name} the chihuahua can sit.");
            }
            else
            {
                Console.WriteLine($"{Name} the chihuahua cannot sit.");
            }
        }

        public override void MakeSound()
        {
            Console.WriteLine("Yip Yip");
        }
    }
}
