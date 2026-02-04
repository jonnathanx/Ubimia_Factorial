using FactorialCore.Models;

namespace FactorialCore.Services;

/// <summary>
/// Interfaz para el servicio de cálculo de factorial.
/// </summary>
public interface IFactorialService
{

    FactorialResult Calculate(int number);

    int MinValue { get; }

    int MaxValue { get; }
}
