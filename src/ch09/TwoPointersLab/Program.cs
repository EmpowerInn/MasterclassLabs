int[] a = { 1, 2, 4, 7, 11 };
int left = 0, right = a.Length - 1;
while (left < right)
{
    long sum = (long)a[left] + a[right];
    if (sum == 9)
    {
        Console.WriteLine($"{left}, {right}");
        break;
    }
    if (sum < 9) left++;
    else right--;
}
