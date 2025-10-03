using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Mammals
{
    internal class Human : MammalAnimals
    {
        private Random random = new Random();
        public bool IsRunning { get; set; }


        public Human(string name, double weight, string habitat,  string diet, bool? isRunning=null)
            : base(name, weight, habitat, diet)
        {
            IsRunning =isRunning ?? (random.Next(0, 2) == 0);//This looks if user writes true or false, otherwise generate random value. (Did it for my self to test new things)
            Age = random.Next(1, 101); //Will get randomly default age between 1-100. 
        
        }


        public void Run()
        {
            if (IsRunning)
            {
                Console.WriteLine($"{Name} is running.");
            }
            else
            {
                Console.WriteLine($"{Name} is not running.");
            }
        }

        public override void MakeSound()
        {
            Console.WriteLine("Tjena Tjena");
        }
    }
}
