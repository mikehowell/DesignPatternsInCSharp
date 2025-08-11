namespace Facade;

class Program
{
    static void Main(string[] args)
    {
        var converter = new VideoConverter();
        converter.ConvertVideo("vacation_video.mp4", "avi");
        Console.WriteLine();
    }
}
