namespace Facade;

public class VideoDecoder
{
    public void Decode(VideoFile file, string format)
    {
        Console.WriteLine($"VideoDecoder: decoding {file.GetFilename()} to {format} format");
    }
}
