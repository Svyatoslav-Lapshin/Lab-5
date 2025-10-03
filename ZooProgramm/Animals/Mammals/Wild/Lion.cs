using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals.Mammals;

namespace ZooProgramm.Animals.Mammals.Wild
{
    internal class Lion : WildMammal
    {

        public bool IsHunting { get; set; }
        public string Color { get; set; }
      
        public Lion(string name, double weight, string habitat,  string diet, string huntingStyle, bool isHunting, string color) 
            : base(name, weight, habitat,  diet, huntingStyle)
        {
            IsHunting = isHunting;
            Color = color;
        }    

        public void Hunt()
        {
            if (IsHunting)
            {
                Console.WriteLine($"{Color}  lion is hunting.");
            }
            else
            {
                Console.WriteLine($"{Color}  lion is not hunting right now.");
            }
        }

        public override void MakeSound()
        {
            Console.WriteLine("Grrrrrrrrrrrrrrr!");
        }
    }
}
