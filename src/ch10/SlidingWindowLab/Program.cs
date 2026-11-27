int[] a = { 2, 1, 5, 1, 3, 2 };
int k = 3;
if (k <= 0 || k > a.Length)
    throw new ArgumentOutOfRangeException(nameof(k));
long sum = 0;
for (int i = 0; i < k; i++) sum += a[i];
long best = sum;
for (int i = k; i < a.Length; i++)
{
    sum += (long)a[i] - a[i - k];
    best = Math.Max(best, sum);
}
Console.WriteLine(best);
