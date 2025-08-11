namespace Decorator;

public class FlatWhiteDecorator : CoffeeDecorator
{
    public FlatWhiteDecorator(Coffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return Coffee.GetDescription() + ", Milk";
    }

    public override double GetCost()
    {
        return Coffee.GetCost() + 2.50;
    }
}
