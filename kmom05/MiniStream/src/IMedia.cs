namespace MiniStream.src;

public interface IMedia // Interface som binder Media och subklasser till nedanstående metoder
{
    List<string> GetMediaInfo();
    string GetInformation();
    string Play();
    string ToFileFormat();
}