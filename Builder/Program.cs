namespace Builder;

class Program
{
    static void Main(string[] args)
    {
        var gamingPc = new ComputerBuilder()
            .WithCpu("Intel i9")
            .WithRam("32GB DDR4")
            .WithStorage("1TB NVMe SSD")
            .WithGraphics("RTX 4080")
            .Build();

        var officePc = new ComputerBuilder()
            .WithCpu("Intel i5")
            .WithRam("16GB DDR4")
            .WithStorage("500GB SSD")
            .Build(); // Graphics optional for office PC

        Console.WriteLine("Gaming PC: " + gamingPc);
        Console.WriteLine("Office PC: " + officePc);
        Console.WriteLine();
    }
}
