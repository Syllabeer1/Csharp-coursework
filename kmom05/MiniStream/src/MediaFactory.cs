namespace MiniStream.src;
public static class MediaFactory
{
 public static IMedia? CreateMedia(List<string> parts)
    {
        IMedia? media = null;
        
        try
        {
            switch (parts[0]) // parts[0] contains media type
            {
                case Movie.MEDIA_TYPE:
                    media = CreateMovie(parts);
                    break;
                case Series.MEDIA_TYPE:
                    media = CreateSeries(parts);
                    break;
                case Podcast.MEDIA_TYPE:
                    media = CreatePodcast(parts);
                    break;
            }
        }
        catch (FormatException)
        {
            media = null;
        }
        catch (ArgumentOutOfRangeException)
        {
            media = null;
        }

        return media;
    }

   
    private static Movie CreateMovie(List<string> parts) // Skapar ett Movie objekt utifrån information i listan och tilldelar filmen ett betyg.
    {
        Movie movie = new Movie(parts[1], int.Parse(parts[2]), parts[3], parts[4], int.Parse(parts[6]));

        movie.Rate(int.Parse(parts[5]));

        return movie;
    }

    
    private static Series CreateSeries(List<string> parts) // Skapar ett Series-objekt utifrån information i listan och tilldelar serien ett betyg.
    {
        Series series = new Series(parts[1], int.Parse(parts[2]), parts[3], parts[4], int.Parse(parts[6]));
        series.Rate(int.Parse(parts[5]));
        
        return series;
    }

    private static Podcast CreatePodcast(List<string> parts) // // Skapar ett Podcast objekt utifrån information i listan.
    {
        return new Podcast(parts[1], int.Parse(parts[2]), parts[3], int.Parse(parts[4]));
    }

  
   public static List<string> MediaPrompts(string type)
    {
        List<string> mediaPrompts = new List<string>();

        switch (type)
        {
            case Movie.MEDIA_TYPE:
                mediaPrompts = Movie.Prompts();
                break;
            case Series.MEDIA_TYPE:
                mediaPrompts = Series.Prompts();
                break;
            case Podcast.MEDIA_TYPE:
                mediaPrompts = Podcast.Prompts();
                break;
        }

        return mediaPrompts;
    }
}
