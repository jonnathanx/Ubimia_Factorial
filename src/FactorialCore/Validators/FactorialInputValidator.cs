namespace FactorialCore.Validators;

// Resultado de una validación de entrada.
public class ValidationResult
{

    public bool IsValid { get; }

    public string? ErrorMessage { get; }

    private ValidationResult(bool isValid, string? errorMessage = null)
    {
        IsValid = isValid;
        ErrorMessage = errorMessage;
    }

    public static ValidationResult Success() => new(true);

    public static ValidationResult Failure(string errorMessage) => new(false, errorMessage);
}

public interface IInputValidator
{

    ValidationResult Validate(int number);
}

public class FactorialInputValidator : IInputValidator
{
    public const int MinValue = 0;

    public const int MaxValue = 25;
    public ValidationResult Validate(int number)
    {
        if (number < MinValue)
        {
            return ValidationResult.Failure(
                $"El número debe ser mayor o igual a {MinValue}. El factorial no está definido para números negativos.");
        }

        if (number > MaxValue)
        {
            return ValidationResult.Failure(
                $"El número no puede ser mayor a {MaxValue}. El resultado sería demasiado largo ({MaxValue}! tiene 26 dígitos).");
        }

        return ValidationResult.Success();
    }
}
