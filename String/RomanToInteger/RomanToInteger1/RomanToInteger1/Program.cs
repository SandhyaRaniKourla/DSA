using System.Text.RegularExpressions;

Console.WriteLine("Hello, String World!");
string input = Console.ReadLine() ?? string.Empty;
if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Please enter a valid Roman numeral.");
    return;
}
//if (!IsValidRoman(input))
//{
//    Console.WriteLine("Invalid Roman numeral. Please enter a valid one.");
//    return;
//}
int result = RomanToInt(input);

int RomanToInt(string input)
{
    var map = new Dictionary<char, int>()
    {
        ['I'] = 1,
        ['V'] = 5,
        ['X'] = 10,
        ['C'] = 100,
        ['D'] = 500,
        ['M'] = 1000
    };
    int result = 0;
   
    for (int i = 0; i < input.Length; i++)
    {
        if (i + 1 < input.Length && map[input[i]] < map[input[i + 1]])
        {
            result -= map[input[i]];
        }
        else
        {
            result += map[input[i]];
        }
    }
    return result;
}

Console.WriteLine($"The integer value of the Roman numeral '{input}' is: {result}");

bool IsValidRoman(string input)
{
    return Regex.IsMatch(input, "^(M{0,3})(CM|CD|D?C{0,3})(XC|XL|L?X{0,3})(IX|IV|V?I{0,3})$");
}