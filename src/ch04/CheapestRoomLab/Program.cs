decimal[] prices = { 150m, 90m, 110m };
bool[] available = { true, false, true };
int best = -1;
for (int i = 0; i < prices.Length; i++)
{
    if (!available[i]) continue;
    if (best == -1 || prices[i] < prices[best])
        best = i;
}
Console.WriteLine(best);
