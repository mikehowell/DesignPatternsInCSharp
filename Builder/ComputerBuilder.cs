namespace Builder;

public class ComputerBuilder
{
    private readonly Computer _computer = new();

    public ComputerBuilder WithCpu(string cpu)
    {
        _computer.Cpu = cpu;
        return this;
    }

    public ComputerBuilder WithRam(string ram)
    {
        _computer.Ram = ram;
        return this;
    }

    public ComputerBuilder WithStorage(string storage)
    {
        _computer.Storage = storage;
        return this;
    }

    public ComputerBuilder WithGraphics(string graphics)
    {
        _computer.Graphics = graphics;
        return this;
    }

    public Computer Build()
    {
        return _computer;
    }
}
