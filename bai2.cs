using System;
using System.Numerics;

class Program
{
    const long MOD = 1000000007;

    static long PowMod(long a, BigInteger b)
    {
        long res = 1;
        a %= MOD;
        while (b > 0)
        {
            if ((b & 1) == 1) res = res * a % MOD;
            a = a * a % MOD;
            b >>= 1;
        }
        return res;
    }

    static void Main()
    {
        BigInteger n = BigInteger.Parse(Console.ReadLine());

        BigInteger odd = (n + 1) / 2;
        BigInteger even = n / 2;

        long ans = PowMod(5, odd) * PowMod(4, even) % MOD;
        Console.WriteLine(ans);
    }
}
