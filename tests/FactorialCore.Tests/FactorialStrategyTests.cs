using System.Numerics;
using FactorialCore.Strategies;

namespace FactorialCore.Tests;

// Tests unitarios para la estratega de calculo de factorial
public class FactorialStrategyTests
{
    private readonly IterativeFactorialStrategy _iterativeStrategy; 

    public FactorialStrategyTests()
    {
        _iterativeStrategy = new IterativeFactorialStrategy(); 
    }

    #region Iterative Strategy Tests

    [Theory]
    [InlineData(0, "1")]
    [InlineData(1, "1")]
    [InlineData(2, "2")]
    [InlineData(3, "6")]
    [InlineData(4, "24")]
    [InlineData(5, "120")]
    [InlineData(10, "3628800")]
    [InlineData(20, "2432902008176640000")]
    public void IterativeStrategy_Calculate_ReturnsCorrectResult(int input, string expected)
    {
        // Act
        var result = _iterativeStrategy.Calculate(input);

        // Assert
        Assert.Equal(BigInteger.Parse(expected), result);
    }

    [Fact]
    public void IterativeStrategy_Calculate_WithMaxValue_ReturnsCorrectResult()
    {
        // Arrange
        const int input = 25;
        var expected = BigInteger.Parse("15511210043330985984000000");

        // Act
        var result = _iterativeStrategy.Calculate(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IterativeStrategy_Calculate_WithNegativeNumber_ThrowsArgumentException()
    {
        // Arrange
        const int input = -1;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _iterativeStrategy.Calculate(input));
    }

    [Fact]
    public void IterativeStrategy_Name_ReturnsIterativo()
    {
        // Assert
        Assert.Equal("Iterativo", _iterativeStrategy.Name);
    }

    #endregion

}
