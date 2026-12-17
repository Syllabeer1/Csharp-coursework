using MyLibrary;

namespace MyLibrary.Tests;

public class CalculatorTest
{
    [Test]
    public void TestAddPositiveNumbers()
    {
        Assert.That(Calculator.Add(6, 4), Is.EqualTo(10), "The sum should be 10.");
    }

    [Test]
    public void TestAddNegativeNumbers()
    {
        Assert.That(Calculator.Add(6, -4), Is.EqualTo(2), "The sum should be 2.");
    }
} 