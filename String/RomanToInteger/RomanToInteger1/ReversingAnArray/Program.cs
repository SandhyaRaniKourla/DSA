// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");
int[] input = new int[] { 1, 4, 3, 2 };

int[] output = ReverseArray(input);
Console.WriteLine(output.ToString());
int[] ReverseArray(int[] input)
{
   int left = 0;
    int right = input.Length - 1;
   while (left < right)
    {
        int temp = input[left];
        input[left] = input[right];
        input[right] = temp;
        left++;
        right--;
    }
    return input;
}