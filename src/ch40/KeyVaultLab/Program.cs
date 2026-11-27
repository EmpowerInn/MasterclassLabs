using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

var client = new SecretClient(
    new Uri("https://kv-hotel-dev-pc01.vault.azure.net/"),
    new DefaultAzureCredential());

KeyVaultSecret secret = await client.GetSecretAsync("PaymentGatewayKey");

// Never print a real secret value; show only that it was retrieved.
Console.WriteLine(
    $"Retrieved {secret.Name} ({secret.Value.Length} characters)");
