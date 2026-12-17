namespace MiniStream.src;

public interface IMedia
{
    List<string> GetMediaInfo();
    string GetInformation();
    string Play();
    string ToFileFormat();
}