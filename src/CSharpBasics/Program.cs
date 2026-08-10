using System;

// ============================================================
// C# Basics - Core Concepts Demo
// ============================================================

Console.WriteLine("=== C# Basics Journey ===\n");

// 1. Variables and Data Types
Console.WriteLine("--- 1. Variables and Data Types ---");
int age = 25;
double salary = 75000.50;
bool isLearning = true;
char grade = 'A';
string name = "Jaydeep";
Console.WriteLine($"Name: {name}, Age: {age}, Salary: {salary:F2}, Grade: {grade}, Learning: {isLearning}");

// 2. Control Flow
Console.WriteLine("\n--- 2. Control Flow ---");
for (int i = 1; i <= 5; i++)
{
    if (i % 2 == 0)
        Console.Write($"{i}(even) ");
    else
        Console.Write($"{i}(odd) ");
}
Console.WriteLine();

// While loop
int count = 1;
while (count <= 3)
{
    Console.WriteLine($"  While iteration: {count}");
    count++;
}

// 3. Arrays
Console.WriteLine("\n--- 3. Arrays ---");
int[] numbers = { 5, 3, 8, 1, 9, 2, 7 };
Console.WriteLine($"Original: [{string.Join(", ", numbers)}]");
Array.Sort(numbers);
Console.WriteLine($"Sorted:   [{string.Join(", ", numbers)}]");
Console.WriteLine($"Max: {numbers[^1]}, Min: {numbers[0]}");

// 4. Methods
Console.WriteLine("\n--- 4. Methods ---");
Console.WriteLine($"Factorial of 5: {Factorial(5)}");
Console.WriteLine($"Fibonacci(7): {Fibonacci(7)}");
Console.WriteLine($"IsPrime(17): {IsPrime(17)}");
Console.WriteLine($"IsPrime(15): {IsPrime(15)}");

// 5. Object-Oriented Programming
Console.WriteLine("\n--- 5. Object-Oriented Programming ---");
var student = new Student("Alice", 20);
student.AddGrade(90);
student.AddGrade(85);
student.AddGrade(92);
student.DisplayInfo();

var postGrad = new PostGradStudent("Bob", 25, "Computer Science");
postGrad.AddGrade(88);
postGrad.AddGrade(95);
postGrad.DisplayInfo();

// 6. Collections
Console.WriteLine("\n--- 6. Collections ---");
var fruits = new System.Collections.Generic.List<string> { "Apple", "Banana", "Cherry" };
fruits.Add("Date");
fruits.Remove("Banana");
Console.WriteLine($"Fruits: [{string.Join(", ", fruits)}]");

var wordCount = new System.Collections.Generic.Dictionary<string, int>();
string sentence = "the quick brown fox jumps over the lazy dog the fox";
foreach (string word in sentence.Split(' '))
    wordCount[word] = wordCount.GetValueOrDefault(word, 0) + 1;
Console.WriteLine("Word frequencies:");
foreach (var (word, freq) in wordCount)
    Console.WriteLine($"  '{word}': {freq}");

// 7. Exception Handling
Console.WriteLine("\n--- 7. Exception Handling ---");
try
{
    int result = SafeDivide(10, 2);
    Console.WriteLine($"10 / 2 = {result}");
    SafeDivide(10, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}
finally
{
    Console.WriteLine("Division operation complete.");
}

Console.WriteLine("\n=== C# Basics Complete ===");

// ---- Helper Methods ----
static long Factorial(int n)
{
    if (n <= 1) return 1;
    return n * Factorial(n - 1);
}

static int Fibonacci(int n)
{
    if (n <= 1) return n;
    int a = 0, b = 1;
    for (int i = 2; i <= n; i++)
        (a, b) = (b, a + b);
    return b;
}

static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}

static int SafeDivide(int a, int b)
{
    if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
    return a / b;
}

// ---- Classes ----
class Student
{
    protected string _name;
    protected int _age;
    private System.Collections.Generic.List<int> _grades = new();

    public Student(string name, int age)
    {
        _name = name;
        _age = age;
    }

    public void AddGrade(int grade) => _grades.Add(grade);

    public double AverageGrade() => _grades.Count == 0 ? 0 : (double)_grades.Sum() / _grades.Count;

    public virtual void DisplayInfo() =>
        Console.WriteLine($"Student: {_name}, Age: {_age}, Avg Grade: {AverageGrade():F1}");
}

class PostGradStudent : Student
{
    private string _major;

    public PostGradStudent(string name, int age, string major) : base(name, age)
    {
        _major = major;
    }

    public override void DisplayInfo() =>
        Console.WriteLine($"PostGrad: {_name}, Age: {_age}, Major: {_major}, Avg Grade: {AverageGrade():F1}");
}
