using Azure.Identity;
using Azure.Messaging.ServiceBus;

const string Namespace = "sb-hotel-dev-pc01.servicebus.windows.net";

await using var client =
    new ServiceBusClient(Namespace, new DefaultAzureCredential());
await using ServiceBusSender sender = client.CreateSender("reservations");

var reservation = new { ReservationId = "RES-1001", Nights = 3, Total = 375m };
var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(reservation))
{
    MessageId = reservation.ReservationId,   // enables duplicate detection
    ContentType = "application/json"
};

await sender.SendMessageAsync(message);
Console.WriteLine($"Sent {reservation.ReservationId}");
