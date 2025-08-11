namespace Observer;

public class NewsChannel : IObserver
{
    private readonly string _channelName;

    public NewsChannel(string name)
    {
        _channelName = name;
    }

    public void Update(string message)
    {
        Console.WriteLine($"{_channelName} received update: {message}");
    }
}
