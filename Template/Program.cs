namespace Template;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Processing Online Order:");
        var onlineOrder = new OnlineOrderProcessor();
        onlineOrder.ProcessOrder();

        Console.WriteLine("\nProcessing In-Store Order:");
        var instoreOrder = new InStoreOrderProcessor();
        instoreOrder.ProcessOrder();
    }
}
