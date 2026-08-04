Console.Write("Enter how many numbers to print: ");
int count = int.Parse(Console.ReadLine());
PrintNumbersBackwards(count);

static void PrintNumbersBackwards(int n)
{
    if (n > 0)
    {
        Console.Write($"{n} ");
        PrintNumbersBackwards(n - 1);
    }
}