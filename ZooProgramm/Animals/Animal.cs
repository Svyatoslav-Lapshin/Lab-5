using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooProgramm.Animals.Mammals;

namespace ZooProgramm.Animals
{
    internal abstract class Animal
    {
        //Random class needs for the random generation in konstruktor 
        private Random random = new Random();
        //String array needs for the random gender generation
        private string[] gender = { "Male", "Female" };
       
        public string Name { get; set; }
        public string Habitat { get; set; }
        public double Weight { get; set; }
      
        //Default properties for all animals
        public int Age { get; set; }
        public string Gender { get; set; }

        public Animal(string name, double weight, string habitat)
        {

            Name = name;
            Weight = weight;
            Habitat = habitat;

            Age = random.Next(1,16); //Will get randomly default age between 1-15
            Gender = gender[random.Next(gender.Length)]; //Will get randomly gender 
        }
        


        public void Infomation()
        {
            Console.WriteLine($"Name: {Name}, Weight: {Weight}kg,  Age: {Age} years, Habitat: {Habitat},Gender: {Gender}");
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }
        
        //Abstract method will overrides in every subclass with animals specifik sound
        public abstract void MakeSound();
       

    }
}
