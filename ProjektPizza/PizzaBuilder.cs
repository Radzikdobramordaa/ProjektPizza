using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektPizza
{
    public abstract class PizzaBuilder
    {
        protected Pizza pizza;

        public PizzaBuilder()
        {
            pizza = new Pizza();
        }

        public abstract void DodajSpod();
        public abstract void DodajWedline();
        public abstract void DodajSer();
        public abstract void DodajWarzywa();
        public abstract void DodajPrzyprawy();

        public Pizza PobierzPizza()
        {
            return pizza;
        }
    }
}
