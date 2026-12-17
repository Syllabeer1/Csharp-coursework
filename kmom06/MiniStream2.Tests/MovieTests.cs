using MiniStream2.src;

namespace MiniStream2.Tests;

[TestFixture]
public class MovieTests
{

    private Movie _movie = new Movie("Katten Maiden", 2026, "Maiden Katt", "Drama", 3 );

    [SetUp]
    public void SetUp()
    {
        this._movie = new Movie("Katten Maiden", 2026, "Maiden Katt", "Drama", 3 );
    }

    [Test]

    public void TestCreateContainsBaseInfoAndOwnInfo()
    {
  
        List<string> info = this._movie.GetMediaInfo();

        //Assert
        Assert.That(info.Count, Is.EqualTo(5));
        Assert.That(info[0], Is.EqualTo("Titel: Katten Maiden"));
        Assert.That(info[1], Is.EqualTo("År: 2026"));
        Assert.That(info[2], Does.Contain("Maiden Katt"));
        Assert.That(info[3], Does.Contain("Drama"));
        Assert.That(info[4], Does.Contain("Antal uppföljare: 3"));
    }

    [Test]

    public void TestAddNumberOfSequelsOk()
    {


        this._movie.AddNumberOfSequels(2); // Positivt testfall för att lägga till antal uppföljare.

        List<string> testInfo = this._movie.GetMediaInfo();

        Assert.That(testInfo[4], Is.EqualTo("Antal uppföljare: 5"));
    }

    [Test]
    public void TestAddNumberOfSequelsNotOk() // Negativt testfall för lägga till antal uppföljare över gränsen inte fungerar
    {

        this._movie.AddNumberOfSequels(8);

        List<string> testInfo = this._movie.GetMediaInfo();

        Assert.That(testInfo[4], Is.Not.EqualTo("Antal uppföljare: 11"));
    }

    [Test]
 
    public void AddNumberOfSequels_Zero_DoesNotChangeCount() // Testar så om användaren matar in 0 uppföljare att antalet inte ändras
    {
        List<string> info = this._movie.GetMediaInfo();

        this._movie.AddNumberOfSequels(0);

        Assert.That(this._movie.GetMediaInfo()[4], Is.EqualTo("Antal uppföljare: 3"));
        
    }


}
