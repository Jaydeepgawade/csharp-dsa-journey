// ============================================================
// Small Project: Console Calculator
// Demonstrates: classes, methods, loops, exception handling
// ============================================================

Console.WriteLine("=== Console Calculator ===");
Console.WriteLine("Supported operations: +  -  *  /  %  ^");
Console.WriteLine("Type 'history' to see past calculations, 'exit' to quit.\n");

var calculator = new Calculator();

while (true)
{
    Console.Write("Enter expression (e.g. 10 + 5): ");
    string? input = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(input)) continue;
    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;
    if (input.Equals("history", StringComparison.OrdinalIgnoreCase))
    {
        calculator.PrintHistory();
        continue;
    }

    try
    {
        double result = calculator.Evaluate(input);
        Console.WriteLine($"  = {result}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  Error: {ex.Message}\n");
    }
}

Console.WriteLine("Goodbye!");

// ---- Calculator class ----
class Calculator
{
    private readonly List<string> _history = new();

    public double Evaluate(string expression)
    {
        string[] parts = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
            throw new ArgumentException("Format must be: <number> <operator> <number>");

        if (!double.TryParse(parts[0], out double a))
            throw new ArgumentException($"Invalid number: {parts[0]}");
        if (!double.TryParse(parts[2], out double b))
            throw new ArgumentException($"Invalid number: {parts[2]}");

        string op = parts[1];
        double result = op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => b == 0 ? throw new DivideByZeroException("Division by zero is not allowed.") : a / b,
            "%" => b == 0 ? throw new DivideByZeroException("Modulo by zero is not allowed.") : a % b,
            "^" => Math.Pow(a, b),
            _ => throw new ArgumentException($"Unknown operator: {op}")
        };

        _history.Add($"{expression} = {result}");
        return result;
    }

    public void PrintHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("  No history yet.\n");
            return;
        }
        Console.WriteLine("  Calculation History:");
        for (int i = 0; i < _history.Count; i++)
            Console.WriteLine($"    {i + 1}. {_history[i]}");
        Console.WriteLine();
    }
}
