namespace Template;

public class OnlineOrderProcessor : OrderProcessor
{
    protected override void ProcessPayment()
    {
        Console.WriteLine("Processing credit card payment online...");
    }

    protected override void SendConfirmation()
    {
        Console.WriteLine("Email confirmation sent to customer");
    }

    protected override void ArrangeShipping()
    {
        Console.WriteLine("Express shipping arranged with tracking number");
    }
}
