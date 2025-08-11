namespace Facade;

public class AudioMixer
{
    public void Fix(VideoFile file)
    {
        Console.WriteLine("AudioMixer: fixing audio in " + file.GetFilename());
    }
}
