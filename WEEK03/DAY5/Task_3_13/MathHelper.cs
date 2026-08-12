namespace Task_3_13;

// Static: Factorial, IsPrime, and GCD are pure functions of their inputs.
// They hold no instance state, need no configuration, and there is never a
// reason to have more than one "version" of them — static keeps call sites
// simple (MathHelper.Factorial(5)) with no object to construct.
public static class MathHelper
{
    public static long Factorial(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        long result = 1;
        for (int i = 2; i <= n; i++) result *= i;
        return result;
    }

    public static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; (long)i * i <= n; i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    public static int GCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }
}
