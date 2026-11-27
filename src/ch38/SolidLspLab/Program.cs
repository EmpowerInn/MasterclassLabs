foreach (IRefundable service in new IRefundable[]
         { new CardRefund(), new WalletRefund() })
    Console.WriteLine(service.Refund(25m));
interface IRefundable
{
    // Accept positive amounts; return refunded amount.
    decimal Refund(decimal amount);
}
class CardRefund : IRefundable
{
    public decimal Refund(decimal amount) => amount > 0
        ? amount : throw new ArgumentOutOfRangeException();
}
class WalletRefund : IRefundable
{
    public decimal Refund(decimal amount) => amount > 0
        ? amount : throw new ArgumentOutOfRangeException();
}
