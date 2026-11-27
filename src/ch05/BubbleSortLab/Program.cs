int[] a = { 5, 1, 4, 2 };
for (int end = a.Length - 1; end > 0; end--)
{
    bool swapped = false;
    for (int j = 0; j < end; j++)
    {
        if (a[j] <= a[j + 1]) continue;
        (a[j], a[j + 1]) = (a[j + 1], a[j]);
        swapped = true;
    }
    if (!swapped) break;
}
Console.WriteLine(string.Join(", ", a));
