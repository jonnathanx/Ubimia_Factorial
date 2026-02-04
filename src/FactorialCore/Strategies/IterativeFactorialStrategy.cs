using System.Numerics;

namespace FactorialCore.Strategies;

public class IterativeFactorialStrategy : IFactorialStrategy
{
    public string Name => "Iterativo";

    public BigInteger Calculate(int n)
    {
        if (n < 0)
            throw new ArgumentException("El número no puede ser negativo", nameof(n));

        if (n <= 1)
            return BigInteger.One;

        BigInteger result = BigInteger.One;
        
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }

        return result;
    }
}
