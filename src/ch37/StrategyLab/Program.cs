var q = new Quote(new Discount());
Console.WriteLine(q.Price(100));
interface IRate { decimal Apply(decimal n); }
class Discount : IRate { public decimal Apply(decimal n) => n * .9m; }
class Quote(IRate rate) { public decimal Price(decimal n) => rate.Apply(n); }
