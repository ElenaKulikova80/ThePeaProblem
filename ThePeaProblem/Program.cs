public class Program
{
    public static void Main()
    {
        string input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input)) return;

        // Разбиваем сначала по '+', затем по '/'
        string[] parts = input.Split('+');
        string[] left = parts[0].Split('/');
        string[] right = parts[1].Split('/');

        long a = long.Parse(left[0]);
        long b = long.Parse(left[1]);
        long c = long.Parse(right[0]);
        long d = long.Parse(right[1]);

        long numerator = a * d + c * b;
        long denominator = b * d;

        // Сокращаем дробь
        long gcd = GetGCD(numerator, denominator);
        numerator /= gcd;
        denominator /= gcd;

        Console.WriteLine($"{numerator}/{denominator}");
    }

    /// <summary>
    /// Алгоритм Евклида для поиска наибольшего общего делителя (НОД)
    /// </summary>
    private static long GetGCD(long x, long y)
    {
        while (y != 0)
        {
            long temp = y;
            y = x % y;
            x = temp;
        }
        return x;
    }
}