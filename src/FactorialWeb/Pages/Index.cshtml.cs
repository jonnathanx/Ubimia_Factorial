using FactorialCore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FactorialWeb.Pages;

/// <summary>
/// PageModel para la calculadora de factorial.
/// Maneja tanto la visualización inicial como el procesamiento del formulario.
/// </summary>
public class IndexModel : PageModel
{
    private readonly IFactorialService _factorialService;
    private readonly ILogger<IndexModel> _logger;

    /// <summary>
    /// Número ingresado por el usuario.
    /// </summary>
    [BindProperty]
    public int? Number { get; set; }

    /// <summary>
    /// Resultado del cálculo del factorial.
    /// </summary>
    public string? Result { get; set; }

    /// <summary>
    /// Mensaje de error si el cálculo falló.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Cantidad de dígitos del resultado.
    /// </summary>
    public int? DigitCount { get; set; }

    /// <summary>
    /// Indica si hay un resultado para mostrar.
    /// </summary>
    public bool HasResult => !string.IsNullOrEmpty(Result);

    /// <summary>
    /// Indica si hay un error para mostrar.
    /// </summary>
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>
    /// Valor mínimo permitido.
    /// </summary>
    public int MinValue => _factorialService.MinValue;

    /// <summary>
    /// Valor máximo permitido.
    /// </summary>
    public int MaxValue => _factorialService.MaxValue;

    public IndexModel(IFactorialService factorialService, ILogger<IndexModel> logger)
    {
        _factorialService = factorialService;
        _logger = logger;
    }

    /// <summary>
    /// Maneja la solicitud GET (carga inicial de la página).
    /// </summary>
    public void OnGet()
    {
        _logger.LogInformation("Página de calculadora de factorial cargada");
    }

    /// <summary>
    /// Maneja la solicitud POST (envío del formulario).
    /// </summary>
    public IActionResult OnPost()
    {
        if (!Number.HasValue)
        {
            ErrorMessage = "Por favor, ingrese un número.";
            _logger.LogWarning("Intento de cálculo sin número");
            return Page();
        }

        _logger.LogInformation("Calculando factorial de {Number}", Number.Value);

        try
        {
            var result = _factorialService.Calculate(Number.Value);

            if (result.IsSuccess)
            {
                Result = result.Value?.ToString();
                DigitCount = Result?.Length;
                _logger.LogInformation("Factorial de {Number} calculado: {Digits} dígitos", 
                    Number.Value, DigitCount);
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
                _logger.LogWarning("Error calculando factorial de {Number}: {Error}", 
                    Number.Value, result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error inesperado: {ex.Message}";
            _logger.LogError(ex, "Excepción calculando factorial de {Number}", Number.Value);
        }

        return Page();
    }
}
