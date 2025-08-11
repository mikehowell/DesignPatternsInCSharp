namespace Decorator;

public class Espresso : Coffee
{
    public override string GetDescription()
    {
        return "Espresso shot";
    }

    public override double GetCost()
    {
        return 2.00;
    }
}
