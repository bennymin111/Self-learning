using System;
using NUnit.Framework;

namespace StringKata;

[TestFixture]
public class StringCalculatorTests
{
    private StringCalculator GetStringCalculator() => new StringCalculator();

    [Test]
    public void EmptyString_ShouldReturnZero()
    {
        var result = GetStringCalculator().Add(string.Empty);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void GivenSingleDigit_ShouldReturnDigit()
    {
        var result = GetStringCalculator().Add("1");
        Assert.That(result, Is.EqualTo(1));
    }

    [TestCase("1,2", 3)]
    [TestCase("2,3", 5)]
    public void GivenTwoNumberComma_ShouldReturnDigitSum(string input, int expected)
    {
        var result = GetStringCalculator().Add(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("1,2,3", 6)]
    [TestCase("2,3,4", 9)]
    public void GivenThreeNumberComma_ShouldReturnDigitSum(string input, int expected)
    {
        var result = GetStringCalculator().Add(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("1\n2,3", 6)]
    [TestCase("2\n3,4", 9)]
    public void GivenThreeDigitWithNewline_ShouldReturnSum(string input, int expected)
    {
        var result = GetStringCalculator().Add(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("//;\n1;2;3", 6)]
    public void GivenCustomDelimiter_ShouldReturnSum(string input, int expected)
    {
        var result = GetStringCalculator().Add(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("-1,-2", "Negative numbers not allowed:-1,-2 ")]
    public void GivenNegativeNumbers_ShouldThrowException(string input, string expectedMessage)
    {
        var ex = Assert.Throws<Exception>(() => GetStringCalculator().Add(input));
        Assert.That(ex!.Message, Is.EqualTo(expectedMessage));
    }

    [TestCase("1,2,3000", 3)]
    [TestCase("1001,2,3", 5)]
    public void GivenNumbersGreaterThan1000_ShouldIgnoreThem(string input, int expected)
    {
        var result = GetStringCalculator().Add(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}
