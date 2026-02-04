using System.Numerics;

namespace FactorialCore.Models;

/// <summary>
/// Representa el resultado de una operación de cálculo factorial.
/// Implementa el patrón Result para manejar éxitos y errores de forma explícita.
/// </summary>
public class FactorialResult
{
    /// <summary>
    /// Indica si la operación fue exitosa.
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// El valor del factorial calculado (solo válido si IsSuccess es true).
    /// </summary>
    public BigInteger? Value { get; private set; }

    /// <summary>
    /// Mensaje de error si la operación falló.
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// El número de entrada para el cual se calculó el factorial.
    /// </summary>
    public int InputNumber { get; private set; }

    private FactorialResult() { }

    /// <summary>
    /// Crea un resultado exitoso con el valor del factorial.
    /// </summary>
    /// <param name="inputNumber">El número de entrada.</param>
    /// <param name="value">El valor del factorial calculado.</param>
    /// <returns>Un FactorialResult exitoso.</returns>
    public static FactorialResult Success(int inputNumber, BigInteger value)
    {
        return new FactorialResult
        {
            IsSuccess = true,
            InputNumber = inputNumber,
            Value = value,
            ErrorMessage = null
        };
    }

    /// <summary>
    /// Crea un resultado de error con el mensaje especificado.
    /// </summary>
    /// <param name="inputNumber">El número de entrada.</param>
    /// <param name="errorMessage">El mensaje de error.</param>
    /// <returns>Un FactorialResult con error.</returns>
    public static FactorialResult Failure(int inputNumber, string errorMessage)
    {
        return new FactorialResult
        {
            IsSuccess = false,
            InputNumber = inputNumber,
            Value = null,
            ErrorMessage = errorMessage
        };
    }
}
