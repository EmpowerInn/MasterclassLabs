try
{
    string input = "invalid";
    int nights = int.Parse(input);
    Console.WriteLine(nights);
}
catch (FormatException ex)
{
    Console.Error.WriteLine(ex.GetType().Name);
}
