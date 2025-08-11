namespace Facade;

// Facade Class
public class VideoConverter
{
    public void ConvertVideo(string filename, string format)
    {
        Console.WriteLine("VideoConverter: Starting conversion process...");

        var file = new VideoFile(filename);
        var audioMixer = new AudioMixer();
        var decoder = new VideoDecoder();
        var codec = new CompressionCodec();

        audioMixer.Fix(file);
        decoder.Decode(file, format);
        codec.Compress(file);

        Console.WriteLine("VideoConverter: Conversion completed!");
    }
}
