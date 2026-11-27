int[] a = { 5, 1, 4, 2 };
Sort(a, new int[a.Length], 0, a.Length);
Console.WriteLine(string.Join(", ", a));
static void Sort(int[] a, int[] temp, int lo, int hi)
{
    if (hi - lo <= 1) return;
    int mid = lo + (hi - lo) / 2;
    Sort(a, temp, lo, mid);
    Sort(a, temp, mid, hi);
    int i = lo, j = mid, k = lo;
    while (i < mid && j < hi)
        temp[k++] = a[i] <= a[j] ? a[i++] : a[j++];
    while (i < mid) temp[k++] = a[i++];
    while (j < hi) temp[k++] = a[j++];
    Array.Copy(temp, lo, a, lo, hi - lo);
}
