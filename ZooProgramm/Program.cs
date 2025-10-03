
using ZooProgramm.Animals;
using ZooProgramm.Animals.Mammals.Domestic;
using ZooProgramm.PLants.Berries;
using ZooProgramm.PLants;
using ZooProgramm.Animals.Mammals.Wild;
using ZooProgramm.Animals.Reptiles;
using ZooProgramm.Animals.Mammals;
using ZooProgramm.Animals.Reptiles.Wild;
using ZooProgramm.Animals.Reptiles.Domestic;


namespace ZooProgramm
{

    //NET25
    //Svyatoslav Lapshin 
    internal class Program
    {
        static void Main(string[] args)
        {

            //An array with all animals 

            Animal[] animals = new Animal[]
            {
              new Bulldog("Bobby", 25.5, "House", "Meat", "John", "Medium", 7),
              new Bulldog("Rocky", 30.0, "Apartment", "Dry food", "Alice", "Large", 9),

              new Chihuahua("Max", 2.8, "House", "Meat", "Oliver", "Tiny", false),
              new Chihuahua("Coco", 3.0, "Apartment", "Mixed", "Sophia", "Small"),

               new Human("Alice", 65.0, "City", "Omnivore", true),   
               new Human("Emma", 55.5, "Town", "Vegetarian"),

               new Gecko("Lizzy", 0.12, "Rainforest", false, "Worms", "Striped"),
               new Gecko("Venom", 0.20, "Desert", true, "Insects", "Green"),

            };

            //With foreach write information about them.
            foreach (var animal in animals)
            {
                animal.Infomation();
                animal.MakeSound();
                Console.WriteLine("-----------------------");
            }

            

        }
    }
}
