Console.WriteLine(Checkout(100m, new LoyaltyDiscount()));
Console.WriteLine(Checkout(100m, new NoDiscount()));
static decimal Checkout(decimal total, IDiscount policy)
    => total - policy.Amount(total);
interface IDiscount { decimal Amount(decimal total); }
class LoyaltyDiscount : IDiscount
{
    public decimal Amount(decimal total) => total * 0.10m;
}
class NoDiscount : IDiscount
{
    public decimal Amount(decimal total) => 0m;
}
