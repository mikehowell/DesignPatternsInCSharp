namespace Decorator;

public class MochaDecorator : CoffeeDecorator
{
    public MochaDecorator(Coffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return Coffee.GetDescription() + ", Chocolate";
    }

    public override double GetCost()
    {
        return Coffee.GetCost() + 2.00;
    }
}
