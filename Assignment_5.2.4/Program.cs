using System.Security.Cryptography;

Console.WriteLine("Please input a string: ");
string input = Console.ReadLine();
int left = 0;
int right = input.Length - 1;

IsPalindrome(input, left, right);


static void IsPalindrome(string str, int left, int right)
{
    if (left >= right)
    {
        Console.WriteLine("The string is a palindrome.");
        return;
    }
    if (str[left] != str[right])
    {
        Console.WriteLine("The string is not a palindrome.");
        return;
    }

    IsPalindrome(str, left + 1, right - 1);
}
