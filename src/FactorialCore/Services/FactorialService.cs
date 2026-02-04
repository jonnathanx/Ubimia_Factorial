using FactorialCore.Exceptions;
using FactorialCore.Models;
using FactorialCore.Strategies;
using FactorialCore.Validators;

namespace FactorialCore.Services;


public class FactorialService : IFactorialService
{
    private readonly IFactorialStrategy _strategy;
    private readonly IInputValidator _validator;

    public int MinValue => FactorialInputValidator.MinValue;

    public int MaxValue => FactorialInputValidator.MaxValue;

    /// <summary>
    /// Constructor con inyección de dependencias.
    /// </summary>
    /// <param name="strategy">Estrategia de cálculo a utilizar.</param>
    /// <param name="validator">Validador de entrada.</param>
    public FactorialService(IFactorialStrategy strategy, IInputValidator validator)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public FactorialService() 
        : this(new IterativeFactorialStrategy(), new FactorialInputValidator())
    {
    }

    public FactorialResult Calculate(int number)
    {
        try
        {
            // Validar entrada
            var validationResult = _validator.Validate(number);
            if (!validationResult.IsValid)
            {
                return FactorialResult.Failure(number, validationResult.ErrorMessage!);
            }

            // Calcular factorial usando la estrategia configurada
            var result = _strategy.Calculate(number);

            return FactorialResult.Success(number, result);
        }
        catch (FactorialException ex)
        {
            return FactorialResult.Failure(number, ex.Message);
        }
        catch (Exception ex)
        {
            return FactorialResult.Failure(number, $"Error inesperado al calcular el factorial: {ex.Message}");
        }
    }
}
