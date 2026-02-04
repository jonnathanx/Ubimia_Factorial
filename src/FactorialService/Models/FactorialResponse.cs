namespace FactorialService.Models;

// DTO para la respuesta del cálculo de factorial.
public class FactorialResponse
{
    public bool Success { get; set; }

    public int InputNumber { get; set; }

    public string? Result { get; set; }

    public string? ErrorMessage { get; set; }

    public int? DigitCount { get; set; }
}
