bool Overlaps(DateOnly a, DateOnly b,
              DateOnly c, DateOnly d)
{
    if (a >= b || c >= d)
        throw new ArgumentException("Invalid stay");
    return a < d && c < b;
}
var start = new DateOnly(2027, 6, 10);
var end = new DateOnly(2027, 6, 13);
Console.WriteLine(Overlaps(start, end,
    new(2027, 6, 12), new(2027, 6, 15)));
Console.WriteLine(Overlaps(start, end,
    new(2027, 6, 13), new(2027, 6, 15)));
