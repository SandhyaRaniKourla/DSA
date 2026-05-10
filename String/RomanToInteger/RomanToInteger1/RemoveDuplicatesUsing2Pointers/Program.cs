// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var result = RemoveDuplicates(new[] { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 });


int RemoveDuplicates(int[] nums)
{
    int left = 0;
    for(int j = 1; j < nums.Length; j++)
    {
        if(nums[j] != nums[left])
        {
            left++;
            nums[left] = nums[j];
        }
    }
    return left + 1;
        
    }
