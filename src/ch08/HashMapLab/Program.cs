int[] a = { 2, 7, 11, 15 };
int target = 9;
var seen = new Dictionary<int, int>();
for (int i = 0; i < a.Length; i++)
{
    if (seen.TryGetValue(target - a[i], out int j))
    {
        Console.WriteLine($"{j}, {i}");
        break;
    }
    seen.TryAdd(a[i], i);
}
var unique = new HashSet<int>(a);
Console.WriteLine(unique.Count);
