var booking = new Reservation(3, 100m);
Console.WriteLine($"Total: {booking.Total():F2}");
new ConfirmationSender().Send("Guest");
record Reservation(int Nights, decimal Rate)
{
    public decimal Total() => Nights * Rate;
}
class ConfirmationSender
{
    public void Send(string guest) =>
        Console.WriteLine($"Confirmation: {guest}");
}
