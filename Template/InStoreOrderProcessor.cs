namespace Template;

public class InStoreOrderProcessor : OrderProcessor
{
    protected override void ProcessPayment()
    {
        Console.WriteLine("Processing cash/card payment at register...");
    }

    protected override void SendConfirmation()
    {
        Console.WriteLine("Printed receipt handed to customer");
    }

    // Override hook method - in-store orders don't need shipping
    protected override bool RequiresShipping()
    {
        return false;  // Customer takes items immediately
    }
}
