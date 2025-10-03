using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.Animals.Reptiles
{
    internal abstract class DomesticReptile : ReptilesAnimals
    {
        public string  FavoriteFood { get; set; }
        public DomesticReptile(string name, double weight, string habitat,  bool isVenomous, string favoriteFood) : base(name, weight, habitat, isVenomous)
        {
            FavoriteFood = favoriteFood;
        }

        public void ShowFavoriteFood()
        {
            Console.WriteLine($"{Name}'s favorite food is {FavoriteFood}.");
        }
    }
}
