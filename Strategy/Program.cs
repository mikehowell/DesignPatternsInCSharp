namespace Strategy;

class Program
{
    static void Main(string[] args)
    {
        var cart = new ShoppingCart();

        // Pay with credit card
        cart.SetPaymentStrategy(new CreditCardPayment("1234-5678-9012-3456"));
        cart.Checkout(99.99m);

        // Switch to PayPal
        cart.SetPaymentStrategy(new PayPalPayment("user@example.com"));
        cart.Checkout(149.99m);
        Console.WriteLine();
    }
}
