using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

// "UseDevelopmentStorage=true" targets the local Azurite emulator.
var container = new BlobContainerClient(
    "UseDevelopmentStorage=true", "receipts");
await container.CreateIfNotExistsAsync();

BlobClient blob = container.GetBlobClient("RES-1001.txt");
await blob.UploadAsync(
    BinaryData.FromString("Reservation RES-1001: 3 nights, USD 375.00"),
    overwrite: true);

var download = await blob.DownloadContentAsync();
Console.WriteLine(download.Value.Content.ToString());

await foreach (var item in container.GetBlobsAsync(
    traits: BlobTraits.None,
    states: BlobStates.None,
    prefix: "RES-",
    cancellationToken: default))
    Console.WriteLine($"Stored: {item.Name}");
