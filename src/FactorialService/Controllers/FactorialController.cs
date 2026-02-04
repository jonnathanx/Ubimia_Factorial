using FactorialCore.Services;
using FactorialService.Models;
using Microsoft.AspNetCore.Mvc;

namespace FactorialService.Controllers;

/// <summary>
/// Controlador para el cálculo del factorial.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FactorialController : ControllerBase
{
    private readonly IFactorialService _factorialService;
    private readonly ILogger<FactorialController> _logger;

    public FactorialController(IFactorialService factorialService, ILogger<FactorialController> logger)
    {
        _factorialService = factorialService;
        _logger = logger;
    }

    /// <summary>
    /// Calcula el factorial de un número entero.
    /// </summary>
    /// <param name="n">El número para calcular el factorial (0-25).</param>
    /// <returns>El resultado del cálculo.</returns>
    /// <response code="200">Cálculo exitoso.</response>
    /// <response code="400">Número fuera del rango válido (0-25).</response>
    /// <response code="500">Error interno del servidor.</response>
    [HttpGet("{n:int}")]
    [ProducesResponseType(typeof(FactorialResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public ActionResult<FactorialResponse> Calculate(int n)
    {
        _logger.LogInformation("Solicitud de cálculo de factorial para n={Number}", n);

        var result = _factorialService.Calculate(n);

        var response = new FactorialResponse
        {
            Success = result.IsSuccess,
            InputNumber = result.InputNumber,
            Result = result.Value?.ToString(),
            ErrorMessage = result.ErrorMessage,
            DigitCount = result.Value?.ToString().Length
        };

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Error en cálculo de factorial para n={Number}: {Error}", n, result.ErrorMessage);

            return BadRequest(new ApiErrorResponse
            {
                StatusCode = 400,
                Message = "Error de validación",
                Details = result.ErrorMessage,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        _logger.LogInformation("Factorial de {Number} calculado exitosamente: {Digits} dígitos",
            n, response.DigitCount);

        return Ok(response);
    }

    /// <summary>
    /// Obtiene información sobre los límites del servicio.
    /// </summary>
    /// <returns>Información sobre valores mínimo y máximo permitidos.</returns>
    [HttpGet("info")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetInfo()
    {
        return Ok(new
        {
            MinValue = _factorialService.MinValue,
            MaxValue = _factorialService.MaxValue,
            Description = "Servicio de cálculo de factorial",
            Version = "1.0.0"
        });
    }
}
