using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

const string Bucket = "hotel-receipts-pc01";
using var s3 = new AmazonS3Client(RegionEndpoint.USEast1);

await s3.PutObjectAsync(new PutObjectRequest
{
    BucketName = Bucket,
    Key = "receipts/RES-1001.txt",
    ContentBody = "Reservation RES-1001: 3 nights, USD 375.00"
});

using GetObjectResponse obj =
    await s3.GetObjectAsync(Bucket, "receipts/RES-1001.txt");
using var reader = new StreamReader(obj.ResponseStream);
Console.WriteLine(await reader.ReadToEndAsync());

var list = await s3.ListObjectsV2Async(new ListObjectsV2Request
{
    BucketName = Bucket,
    Prefix = "receipts/"
});
// SDK v4 returns null instead of an empty list when nothing matches.
foreach (S3Object item in list.S3Objects ?? new List<S3Object>())
    Console.WriteLine($"Stored: {item.Key} ({item.Size} bytes)");
