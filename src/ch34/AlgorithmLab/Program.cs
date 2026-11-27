int[] values = { 5, 2, 4, 1 };
for (int i = 0; i < values.Length - 1; i++)
{
    for (int j = 0; j < values.Length - 1 - i; j++)
    {
        if (values[j] > values[j + 1])
            (values[j], values[j + 1]) =
                (values[j + 1], values[j]);
    }
}
Console.WriteLine(string.Join(", ", values));
