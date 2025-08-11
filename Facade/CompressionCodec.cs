namespace Facade;

public class CompressionCodec
{
    public void Compress(VideoFile file)
    {
        Console.WriteLine("CompressionCodec: compressing " + file.GetFilename());
    }
}
