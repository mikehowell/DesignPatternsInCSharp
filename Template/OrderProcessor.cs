namespace Template;

public abstract class OrderProcessor
{
    // TEMPLATE METHOD - defines the order processing workflow
    public void ProcessOrder()
    {
        ValidateOrder();       // Common step
        CalculateTotal();      // Common step
        ProcessPayment();      // Variable step - different for online vs in-store

        if (RequiresShipping())  // Hook method
        {
            ArrangeShipping(); // Variable step
        }

        SendConfirmation();    // Variable step
        LogOrder();           // Common step
    }

    // Common methods - same for all order types
    private void ValidateOrder()
    {
        Console.WriteLine("Validating order items and quantities...");
    }

    private static void CalculateTotal()
    {
        Console.WriteLine("Calculating order total with taxes...");
    }

    private static void LogOrder()
    {
        Console.WriteLine("Order logged to database");
    }

    // Abstract methods - must be implemented by concrete classes
    protected abstract void ProcessPayment();
    protected abstract void SendConfirmation();

    // Hook method - default implementation, can be overridden
    protected virtual bool RequiresShipping()
    {
        return true;  // Most orders need shipping
    }

    // Virtual method - default implementation, can be overridden
    protected virtual void ArrangeShipping()
    {
        Console.WriteLine("Standard shipping arranged");
    }
}
