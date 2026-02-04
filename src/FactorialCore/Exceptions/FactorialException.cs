namespace FactorialCore.Exceptions;


public class FactorialException : Exception
{
    public string ErrorCode { get; }

    public int? InputValue { get; }

    public FactorialException(string message) 
        : base(message)
    {
        ErrorCode = "FACTORIAL_ERROR";
    }

    public FactorialException(string message, string errorCode) 
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public FactorialException(string message, string errorCode, int inputValue) 
        : base(message)
    {
        ErrorCode = errorCode;
        InputValue = inputValue;
    }

    public FactorialException(string message, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = "FACTORIAL_ERROR";
    }

    public static FactorialException NegativeNumber(int value)
    {
        return new FactorialException(
            $"El número {value} es negativo. El factorial solo está definido para números enteros no negativos.",
            "NEGATIVE_NUMBER",
            value);
    }

    public static FactorialException ExceedsMaximum(int value, int maximum)
    {
        return new FactorialException(
            $"El número {value} excede el máximo permitido de {maximum}. El resultado sería demasiado grande.",
            "EXCEEDS_MAXIMUM",
            value);
    }
}
