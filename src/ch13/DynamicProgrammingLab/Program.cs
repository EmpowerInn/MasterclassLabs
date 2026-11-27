int[] a = { -2, 1, -3, 4, -1, 2, 1, -5 };
if (a.Length == 0) throw new ArgumentException();
long ending = a[0], best = a[0];
for (int i = 1; i < a.Length; i++)
{
    ending = Math.Max((long)a[i], ending + a[i]);
    best = Math.Max(best, ending);
}
Console.WriteLine(best);
