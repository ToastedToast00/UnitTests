// See https://aka.ms/new-console-template for more information
using CPW211_UnitTestStarterCode;

Console.WriteLine("Hello, World!");
Main(args);

//unit tests are pretty cool, I watched a lot of videos on my phone at a relatives house when no internet.
static void Main(string[] args)
    {
        Console.WriteLine("Running SimpleMath Tests...\n");

        RunAddTests();
        RunMultiplyTests();
        RunDivideValidTests();
        RunDivideByZeroTest();
        RunSubtractTests();

        Console.WriteLine("\nAll tests completed.");
}

static void RunAddTests()
    {
    Console.WriteLine("Add Tests:");
    double[,] testCases = { { 5, 10 }, { 0, 100 }, { -1, -10 }, { 0, -0 } };
    foreach (var i in Enumerable.Range(0, testCases.GetLength(0)))
    {
        double a = testCases[i, 0];
        double b = testCases[i, 1];
        double expected = a + b;
        double actual = SimpleMath.Add(a, b);
        Console.WriteLine($"Add({a}, {b}) = {actual} | Expected: {expected} | {(actual == expected ? "PASS" : "FAIL")}");
    }
}

static void RunMultiplyTests()
{
    Console.WriteLine("\nMultiply Tests:");
    double[,] testCases = { { 2, 3 }, { -4, 5 }, { 0, 10 } };
    foreach (var i in Enumerable.Range(0, testCases.GetLength(0)))
    {
        double a = testCases[i, 0];
        double b = testCases[i, 1];
        double expected = a * b;
        double actual = SimpleMath.Multiply(a, b);
        Console.WriteLine($"Multiply({a}, {b}) = {actual} | Expected: {expected} | {(actual == expected ? "PASS" : "FAIL")}");
    }
}

static void RunDivideValidTests()
{
    Console.WriteLine("\nDivide (Valid) Tests:");
    double[,] testCases = { { 10, 2 }, { -20, 4 }, { 5.5, 2.2 } };
    foreach (var i in Enumerable.Range(0, testCases.GetLength(0)))
    {
        double a = testCases[i, 0];
        double b = testCases[i, 1];
        double expected = a / b;
        double actual = SimpleMath.Divide(a, b);
        bool pass = Math.Abs(expected - actual) < 0.0001;
        Console.WriteLine($"Divide({a}, {b}) = {actual} | Expected: {expected} | {(pass ? "PASS" : "FAIL")}");
    }
}

static void RunDivideByZeroTest()
{
    Console.WriteLine("\nDivide by Zero Test:");
    try
    {
        SimpleMath.Divide(10, 0);
        Console.WriteLine("Divide(10, 0) did NOT throw exception | FAIL");
    }
    catch (ArgumentException ex)
    {
        bool correctMessage = ex.Message == "Denominator cannot be zero";
        Console.WriteLine($"Divide(10, 0) threw ArgumentException | {(correctMessage ? "PASS" : "FAIL")} | Message: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Divide(10, 0) threw unexpected exception type: {ex.GetType().Name} | FAIL");
    }
}

static void RunSubtractTests()
{
    Console.WriteLine("\nSubtract Tests:");
    double[,] testCases = { { 10, 5 }, { -3, -7 }, { 0, 100 } };
    foreach (var i in Enumerable.Range(0, testCases.GetLength(0)))
    {
        double a = testCases[i, 0];
        double b = testCases[i, 1];
        double expected = a - b;
        double actual = SimpleMath.Subtract(a, b);
        Console.WriteLine($"Subtract({a}, {b}) = {actual} | Expected: {expected} | {(actual == expected ? "PASS" : "FAIL")}");
    }
}
