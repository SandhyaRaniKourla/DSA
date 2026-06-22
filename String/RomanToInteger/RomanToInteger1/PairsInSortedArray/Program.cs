// See https://aka.ms/new-console-template for more information

var result = TwoSum(new int[] { 2, 3, 4 }, 6);
//var result = TwoSum(new int[] { 5, 25, 75 }, 100);
Console.WriteLine(string.Join(", ", result));


int[] TwoSum(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    while (left < right)
    {
        int sum = numbers[left] + numbers[right];
        if (sum == target)
        {
            return new int[] { left + 1, right + 1 };
        }
        else if (sum < target)
        {
            left++;
        }
        else
        {
            right--;
        }
    }
    return new int[0];
}
