using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektPizza
{
    public class PizzaPepperoniBuilder : PizzaBuilder
    {
        public override void DodajSpod()
        {
            pizza.Spod = "Grube ciasto";
        }

        public override void DodajWedline()
        {
            pizza.Wedlina = "Pepperoni";
        }

        public override void DodajSer()
        {
            pizza.Ser = "Mozzarella";
        }

        public override void DodajWarzywa()
        {
            pizza.Warzywa = "Cebula";
        }

        public override void DodajPrzyprawy()
        {
            pizza.Przyprawy = "Oregano";
        }
    }
}
