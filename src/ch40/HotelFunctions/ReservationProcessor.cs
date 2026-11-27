using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace HotelFunctions;

public class ReservationProcessor(ILogger<ReservationProcessor> logger)
{
    [Function("ProcessReservation")]
    public void Run(
        [ServiceBusTrigger("reservations", Connection = "ServiceBus")]
        ServiceBusReceivedMessage message)
    {
        logger.LogInformation("Processing {Id}: {Body}",
            message.MessageId, message.Body.ToString());
    }
}
