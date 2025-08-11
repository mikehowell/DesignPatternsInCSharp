namespace Decorator;

public abstract class CoffeeDecorator : Coffee
{
    protected Coffee Coffee;

    protected CoffeeDecorator(Coffee coffee)
    {
        Coffee = coffee;
    }
}
