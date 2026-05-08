Console.WriteLine("Enter the string to check if it is a palindrome:");
string? input = Console.ReadLine();
string? trimmedInput = input.Replace(" ", "");
int left = 0;
int right = trimmedInput.Length - 1;

while (left < right)
{
    if (trimmedInput[left] != trimmedInput[right])
    {
        Console.WriteLine("String is not a palindrome.");
        return; 
    }
    left++;
    right--;
}
Console.WriteLine("String is a palindrome.");