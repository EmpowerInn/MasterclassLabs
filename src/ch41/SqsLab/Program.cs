using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;

using var sqs = new AmazonSQSClient(RegionEndpoint.USEast1);
string queueUrl = (await sqs.GetQueueUrlAsync("reservations")).QueueUrl;

await sqs.SendMessageAsync(queueUrl,
    """{"ReservationId":"RES-1001","Nights":3}""");
Console.WriteLine("Sent RES-1001");

var received = await sqs.ReceiveMessageAsync(new ReceiveMessageRequest
{
    QueueUrl = queueUrl,
    MaxNumberOfMessages = 1,
    WaitTimeSeconds = 10        // long polling
});

foreach (Message message in received.Messages ?? new List<Message>())
{
    Console.WriteLine($"Received: {message.Body}");
    await sqs.DeleteMessageAsync(queueUrl, message.ReceiptHandle);
}
