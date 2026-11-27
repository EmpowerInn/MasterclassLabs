int[] data = Enumerable.Range(0, 1024).ToArray();
int target = 1024;
int linear = 0;
foreach (int value in data)
{
    linear++;
    if (value == target) break;
}
int lo = 0, hi = data.Length - 1, binary = 0;
while (lo <= hi)
{
    binary++;
    int mid = lo + (hi - lo) / 2;
    if (data[mid] == target) break;
    if (data[mid] < target) lo = mid + 1;
    else hi = mid - 1;
}
Console.WriteLine($"{linear}, {binary}");
