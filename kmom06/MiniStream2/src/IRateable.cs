namespace MiniStream2.src;

public interface IRateable // Interface som binder Video och dess subklasser att implementera detta.
{

    int GetRating();
    bool Rate(int rating);

}
