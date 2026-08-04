Console.Write("Enter how many numbers to print: ");
int count = int.Parse(Console.ReadLine());
PrintNumbers(count);

static void PrintNumbers(int n)
{
    if (n > 0)
    {
        PrintNumbers(n - 1); // Pushes numbers onto stack starting at n and working down to 1
        Console.Write($"{n} "); // Prints from the top of the stack (which is 1)
    }
}