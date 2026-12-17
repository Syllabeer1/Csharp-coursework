using MiniStream2.src;

namespace MiniStream2.Tests;

[TestFixture]
public class PodcastTests
{
    private Podcast _podcast = new Podcast("Teknikpodden", 2025, "Anna Svensson", 42);

    [SetUp]
    public void SetUp()
    {
        this._podcast = new Podcast("Teknikpodden", 2025, "Anna Svensson", 42);
    }

    [Test]
    public void TestCreateContainsBaseInfoAndOwnInfo()
    {
  
        List<string> info = this._podcast.GetMediaInfo();

        //Assert
        Assert.That(info.Count, Is.EqualTo(4));
        Assert.That(info[0], Is.EqualTo("Titel: Teknikpodden"));
        Assert.That(info[1], Is.EqualTo("År: 2025"));
        Assert.That(info[2], Does.Contain("Anna Svensson"));
        Assert.That(info[3], Does.Contain("42"));
    }

    [Test]
    public void TestAddNumberOfEpisodesOk() // Positivt testfall för att lägga till antal uppföljare.
    {


        this._podcast.AddNumberOfEpisodes(6);

        List<string> testInfo = this._podcast.GetMediaInfo();

        Assert.That(testInfo[3], Is.EqualTo("Antal avsnitt: 48"));
    }

    [Test]
    public void TestAddNumberOfEpisodesNotOk() // Negativt testfall för lägga till antal uppföljare över gränsen inte fungerar
    {

        this._podcast.AddNumberOfEpisodes(10);

        List<string> testInfo = this._podcast.GetMediaInfo();

        Assert.That(testInfo[3], Is.Not.EqualTo("Antal avsnitt: 52"));
    }

    [Test]

    public void TestIfGetEpisodesMethodWork() // Testa så att metoden som returnerar antal avsnitt fungerar, positivt testfall
    {
        int NrOfEpisodesTest = this._podcast.GetEpisodes();

        Assert.That(NrOfEpisodesTest, Is.EqualTo(42));
    }

    [Test]
    public void TestIfGetEpisodesMethodNotWork() // Testa så att metoden som returnerar antal avsnitt fungerar, negativt testfall
    {
        int NrOfEpisodesTest = this._podcast.GetEpisodes();

        Assert.That(NrOfEpisodesTest, Is.Not.EqualTo(55));
    }
}
