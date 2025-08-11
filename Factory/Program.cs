namespace Factory;

class Program
{
    static void Main(string[] args)
    {
        IAnimal dog = AnimalFactory.CreateAnimal("dog");
        IAnimal cat = AnimalFactory.CreateAnimal("cat");

        Console.WriteLine($"Dog says: {dog.MakeSound()}");

        Console.WriteLine($"Cat says: {cat.MakeSound()}");

        Console.WriteLine();
    }
}
