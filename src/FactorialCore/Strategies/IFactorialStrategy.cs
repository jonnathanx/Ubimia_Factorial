using System.Numerics;

namespace FactorialCore.Strategies;

/// <summary>
/// Interfaz para el patrón Strategy del cálculo de factorial.
/// Permite diferentes implementaciones del algoritmo.
/// </summary>
public interface IFactorialStrategy
{

    string Name { get; }

    BigInteger Calculate(int n);
}
