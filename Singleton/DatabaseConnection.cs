namespace Singleton;

public sealed class DatabaseConnection
{
    private static DatabaseConnection? _instance = null;
    private static readonly object LockObject = new();

    private DatabaseConnection()
    {
        Console.WriteLine("Database connection established!");
    }

    public static DatabaseConnection? Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (LockObject)
                {
                    if (_instance == null)
                    {
                        _instance = new DatabaseConnection();
                    }
                }
            }
            return _instance;
        }
    }

    public void ExecuteQuery(string query)
    {
        Console.WriteLine($"Executing query: {query}");
    }
}
