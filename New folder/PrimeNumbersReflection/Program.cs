using System.Reflection;

// A simple class to inspect
var calculator = new PrimeCalculator();
var type       = calculator.GetType();

// 1. Print type name
Console.WriteLine($"Type: {type.Name}");

// 2. Print all public methods
Console.WriteLine("\nMethods found via Reflection:");
foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.DeclaredOnly | BindingFlags.Instance))
    Console.WriteLine($"  - {method.Name}");

// 3. Invoke a method by name at runtime
var isPrime = type.GetMethod("IsPrime")!;

Console.WriteLine("\nResults:");
foreach (var number in new[] { 2, 7, 10, 13, 18 })
{
    var result = isPrime.Invoke(calculator, [number]);
    Console.WriteLine($"  IsPrime({number}) = {result}");
}

class PrimeCalculator
{
    public bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }
}
