var service = new BookingService(new ConsoleNotifier());
service.Book("Guest");
interface INotifier { void Notify(string message); }
class ConsoleNotifier : INotifier
{
    public void Notify(string message) =>
        Console.WriteLine(message);
}
class BookingService
{
    private readonly INotifier notifier;
    public BookingService(INotifier notifier)
        => this.notifier = notifier;
    public void Book(string guest)
        => notifier.Notify($"Booked: {guest}");
}
