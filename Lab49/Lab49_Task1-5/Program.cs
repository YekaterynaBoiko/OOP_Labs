using System.Linq;

int[] nums = [1, 9, 3, 4, 8, 6, 4, 2, 7, 3];
int[][] image =
{
    [0, 1, 0, 0],
    [1, 0, 1, 1],
    [0, 0, 0, 1],
    [1, 1, 1, 0]
};

// Task 1
Console.WriteLine("Task 1: ");
Console.WriteLine($"\n {string.Join(", ", nums.Select(n => n * n).OrderBy(n => n).ToArray())}");

// Task 2
Console.WriteLine($"\nTask 2: ");
Console.WriteLine($"\n{string.Join(", ", nums.OrderBy(n => n % 2 != 0))}");

// Task 3
Console.WriteLine($"\nTask 3: ");
Console.WriteLine($"\n{string.Join(", ", Enumerable.Range(1, nums.Length).Where(n => !(nums.Contains(n))))}");

// Task 4
Console.WriteLine($"\nTask 4: ");
Console.WriteLine($"\n{string.Join(", \n", image.Select(i => string.Join(", ", i.Reverse().Select(i => 1 - i).ToArray())))}");

// Task 5
Console.WriteLine($"\nTask 5: ");
Console.WriteLine($"\n{string.Join(", ", nums.Where(x => nums.Count(n => n == x) == 2).Where((x, i) => !nums.Any(n => n == x && Array.IndexOf(nums, n) < i)))}");