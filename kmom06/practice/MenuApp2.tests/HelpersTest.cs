namespace MenuApp2.tests;

using MenuApp2.src;

[TestFixture]
public class HelpersTest
{
    [Test]
    public void TestIfGetRandomNumberIsGreaterOrEqualTo10()
    {
        int no = Helpers.GetRandomNumberFrom10To20();

        Assert.That(no, Is.GreaterThanOrEqualTo(10));
    }

    [Test]
    public void TestIfGetRandomNumberIsSmallerOrEqualTo20()
    {
        int no = Helpers.GetRandomNumberFrom10To20();

        Assert.That(no, Is.LessThanOrEqualTo(20));
    }

     [Test]
    public void TestIfCheckIfAdultOkWhen12()
    {
        string message = Helpers.CheckIfAdult(12);

        Assert.That(message, Is.EqualTo("Du är inte myndig"));
    }

    [Test]
    public void TestIfCheckIfAdultOkWhen44()
    {
        string message = Helpers.CheckIfAdult(44);

        Assert.That(message, Is.EqualTo("Grattis - du är myndig"));
    }

    [TestCase(10, "Du är inte myndig")]
    [TestCase(18, "Grattis - du är myndig")]
    [TestCase(78, "Grattis - du är myndig")]

    public void TestIfCheckIf18(int age, string info)

    {
        string message = Helpers.CheckIfAdult(age);

        Assert.That(message, Is.EqualTo($"{info}"), "Legal Age is 18 and above");
    }


    
}