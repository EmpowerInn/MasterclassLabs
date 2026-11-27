decimal Quote(int nights, decimal rate)
{
    if (nights <= 0 || rate < 0)
        throw new ArgumentOutOfRangeException();
    decimal total = nights * rate;
    return decimal.Round(
        nights >= 7 ? total * 0.90m : total, 2);
}
Console.WriteLine(Quote(3, 125m));
Console.WriteLine(Quote(7, 125m));
