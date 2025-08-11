namespace Facade;

public class VideoFile
{
    private readonly string _filename;

    public VideoFile(string filename)
    {
        _filename = filename;
    }

    public string GetFilename() => _filename;
}
