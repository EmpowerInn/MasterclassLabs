if (int.TryParse("invalid", out int nights) && nights > 0)
    Console.WriteLine(nights);
else
    Console.WriteLine("Invalid number of nights");
