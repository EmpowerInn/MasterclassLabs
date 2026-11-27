using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;

using var client = new AmazonSecretsManagerClient(RegionEndpoint.USEast1);
var response = await client.GetSecretValueAsync(new GetSecretValueRequest
{
    SecretId = "hotel/payment-gateway-key"
});

// Never print a real secret value; show only that it was retrieved.
int length = response.SecretString?.Length ?? 0;
Console.WriteLine($"Retrieved {response.Name} ({length} characters)");
