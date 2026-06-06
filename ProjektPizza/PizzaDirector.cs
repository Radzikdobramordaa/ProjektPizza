using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektPizza
{
    public class PizzaDirector
    {
        private readonly PizzaBuilder _builder;

        public PizzaDirector(PizzaBuilder builder)
        {
            _builder = builder;
        }

        public void ZbudujPizza()
        {
            _builder.DodajSpod();
            _builder.DodajWedline();
            _builder.DodajSer();
            _builder.DodajWarzywa();
            _builder.DodajPrzyprawy();
        }
    }
}
