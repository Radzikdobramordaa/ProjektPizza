using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektPizza
{
    public class Pizza
    {
        public string Spod { get; set; }
        public string Wedlina { get; set; }
        public string Ser { get; set; }
        public string Warzywa { get; set; }
        public string Przyprawy { get; set; }

        public void Wyswietl()
        {
            Console.WriteLine("=== PIZZA ===");
            Console.WriteLine($"Spód: {Spod}");
            Console.WriteLine($"Wędlina: {Wedlina}");
            Console.WriteLine($"Ser: {Ser}");
            Console.WriteLine($"Warzywa: {Warzywa}");
            Console.WriteLine($"Przyprawy: {Przyprawy}");
        }
    }
}
