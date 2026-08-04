// Prompt user for input string
Console.Write("Please enter your sentence: ");
string input = Console.ReadLine();
string lastWord = "";

// Start from the end and determine the word 
int i = input.Length - 1;

// Skip any trailing spaces
while (i >= 0 && input[i] == ' ') 
{
    i--;
}

// Stop at the first space or the beginning of the string
while (i >= 0 && input[i] != ' ') 
{
    // Prepend the character to lastWord
    lastWord = input[i].ToString() + lastWord;
    i--;
}

Console.WriteLine($"The last word is \"{lastWord}\" with length {lastWord.Length}.");