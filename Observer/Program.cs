namespace Observer;

class Program
{
    static void Main(string[] args)
    {
        var newsAgency = new NewsAgency();
        var cnn = new NewsChannel("CNN");
        var bbc = new NewsChannel("BBC");

        newsAgency.Attach(cnn);
        newsAgency.Attach(bbc);

        newsAgency.SetNews("Major breakthrough in AI technology!");
        Console.WriteLine();
    }
}
