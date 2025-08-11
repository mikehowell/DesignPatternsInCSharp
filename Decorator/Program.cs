namespace Decorator;

class Program
{
    static void Main(string[] args)
    {
        Coffee coffee = new Espresso();
        Console.WriteLine($"{coffee.GetDescription()} - ${coffee.GetCost():F2}");

        coffee = new FlatWhiteDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} - ${coffee.GetCost():F2}");

        coffee = new MochaDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} - ${coffee.GetCost():F2}");
        Console.WriteLine();
    }
}
