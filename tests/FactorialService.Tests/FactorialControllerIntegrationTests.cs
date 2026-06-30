using System.Net;
using System.Net.Http.Json;
using FactorialService.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FactorialService.Tests;

// Tests de integracion para la API de Factorial.
public class FactorialControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FactorialControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    #region Casos Ok.  Esto es un prueba de borrado

    [Theory]
    [InlineData(0, "1")]
    [InlineData(1, "1")]
    [InlineData(5, "120")]
    [InlineData(10, "3628800")]
    [InlineData(25, "15511210043330985984000000")]
    public async Task GetFactorial_ValidNumbers_ReturnsOkWithCorrectResult(int input, string expected)
    {
        // Act
        var response = await _client.GetAsync($"/api/factorial/{input}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<FactorialResponse>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(input, result.InputNumber);
        Assert.Equal(expected, result.Result);
    }

    [Fact]
    public async Task GetFactorial_ValidNumber_ReturnsDigitCount()
    {
        // Act
        var response = await _client.GetAsync("/api/factorial/10");

        // Assert
        var result = await response.Content.ReadFromJsonAsync<FactorialResponse>();
        Assert.NotNull(result);
        Assert.Equal(7, result.DigitCount); // 3628800 tiene 7 dígitos
    }

    #endregion

    #region Casos de Error

    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    [InlineData(-100)]
    public async Task GetFactorial_NegativeNumbers_ReturnsBadRequest(int input)
    {
        // Act
        var response = await _client.GetAsync($"/api/factorial/{input}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    #endregion

}
