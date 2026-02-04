using System.Numerics;
using FactorialCore.Services;
using FactorialCore.Strategies;
using FactorialCore.Validators;

namespace FactorialCore.Tests;

// Tests unitarios para el servicio de factorial.
public class FactorialServiceTests
{
    private readonly FactorialService _service;

    public FactorialServiceTests()
    {
        _service = new FactorialService();
    }


    [Theory]
    [InlineData(0, "1")]
    [InlineData(1, "1")]
    [InlineData(5, "120")]
    [InlineData(10, "3628800")]
    public void Calculate_ValidNumbers_ReturnsSuccess(int input, string expected)
    {
        // Act
        var result = _service.Calculate(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(input, result.InputNumber);
        Assert.NotNull(result.Value);
        Assert.Equal(BigInteger.Parse(expected), result.Value);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Calculate_MaxValue_ReturnsSuccess()
    {
        // Arrange
        const int input = 25;

        // Act
        var result = _service.Calculate(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(26, result.Value?.ToString().Length); // 25! tiene 26 dígitos
    }

 
    [Fact]
    public void Calculate_ExceedsMaximum_ReturnsFailure()
    {
        // Arrange
        const int input = 26;

        // Act
        var result = _service.Calculate(input);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(input, result.InputNumber);
        Assert.Null(result.Value);
        Assert.NotNull(result.ErrorMessage);
    }


    [Fact]
    public void MinValue_Returns0()
    {
        Assert.Equal(0, _service.MinValue);
    }

    [Fact]
    public void MaxValue_Returns25()
    {
        Assert.Equal(25, _service.MaxValue);
    }
 
}
