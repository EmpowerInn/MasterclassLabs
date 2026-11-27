var a = Pool.Get("USD"); var b = Pool.Get("USD");
Console.WriteLine(ReferenceEquals(a,b));
record Currency(string Code);
static class Pool {
 static readonly Dictionary<string,Currency> items = new();
 public static Currency Get(string code) {
  if (!items.TryGetValue(code,out var c)) items[code] = c = new(code);
  return c;
 }
}
