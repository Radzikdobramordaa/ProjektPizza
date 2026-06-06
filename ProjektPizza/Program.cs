using ProjektPizza;

internal class Program
{
    private static void Main()
    {
        PizzaBuilder builder = new PizzaPepperoniBuilder();
        PizzaDirector director = new PizzaDirector(builder);
        director.ZbudujPizza();
        Pizza pizza = builder.PobierzPizza();
        pizza.Wyswietl();
    }
}