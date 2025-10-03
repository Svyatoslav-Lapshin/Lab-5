using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooProgramm.PLants
{
    internal abstract class Plant
    {
        public string Name { get; set; }
        public string PlanType { get; set; }
        public bool IsVenomous { get; set; }

        public bool CanEat { get; set; }

        protected Plant(string name, string planType,bool isVenomous, bool canEat)
        {
            Name= name;
            PlanType = planType;
            IsVenomous = isVenomous;
            CanEat = canEat;
        }


        public abstract void InformationAbout();

    }
}
