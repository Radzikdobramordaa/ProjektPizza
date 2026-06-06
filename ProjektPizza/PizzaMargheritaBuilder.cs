using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektPizza
{
    public class PizzaMargheritaBuilder : PizzaBuilder
    {
        public override void DodajSpod()
        {
            pizza.Spod = "Cienkie ciasto";
        }

        public override void DodajWedline()
        {
            pizza.Wedlina = "Brak";
        }

        public override void DodajSer()
        {
            pizza.Ser = "Mozzarella";
        }

        public override void DodajWarzywa()
        {
            pizza.Warzywa = "Pomidory";
        }

        public override void DodajPrzyprawy()
        {
            pizza.Przyprawy = "Bazylia";
        }
    }
}
