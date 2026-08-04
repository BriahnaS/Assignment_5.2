Console.Write("Enter how many numbers to print: ");
int count = int.Parse(Console.ReadLine());
PrintNumbersBackwards(count);

static void PrintNumbersBackwards(int n)
{
    if (n > 0)
    {
        Console.Write($"{n} "); // Prints the current number
        PrintNumbersBackwards(n - 1); // Recursively calls the function with n-1 until n is 0
    }
}