int[] a = { 1, 3, 5, 7, 9 };
int lo = 0, hi = a.Length - 1, result = -1;
while (lo <= hi)
{
    int mid = lo + (hi - lo) / 2;
    if (a[mid] == 7) { result = mid; break; }
    if (a[mid] < 7) lo = mid + 1;
    else hi = mid - 1;
}
Console.WriteLine(result);
