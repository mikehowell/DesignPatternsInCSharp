namespace Observer;

public class NewsAgency : ISubject
{
    private readonly List<IObserver> _observers = [];
    private string latestNews;

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine("Observer subscribed to news updates");
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine("Observer unsubscribed from news updates");
    }

    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message);
        }
    }

    public void SetNews(string news)
    {
        latestNews = news;
        Console.WriteLine($"News Agency: Breaking news - {news}");
        Notify(news);
    }
}
