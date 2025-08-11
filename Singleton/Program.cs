namespace Singleton;

class Program
{
    static void Main(string[] args)
    {
        var db1 = DatabaseConnection.Instance;
        var db2 = DatabaseConnection.Instance;

        Console.WriteLine($"Are both instances the same? {ReferenceEquals(db1, db2)}");

        db1?.ExecuteQuery("SELECT * FROM Users");
        db2?.ExecuteQuery("SELECT * FROM Products");
        Console.WriteLine();
    }
}
