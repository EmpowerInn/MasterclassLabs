using Amazon.Lambda.Core;

[assembly: LambdaSerializer(
    typeof(Amazon.Lambda.Serialization.SystemTextJson
        .DefaultLambdaJsonSerializer))]

namespace QuoteLambda;

public record QuoteRequest(int Nights, decimal Rate);
public record QuoteResponse(int Nights, decimal Total);

public class Function
{
    public QuoteResponse FunctionHandler(
        QuoteRequest input, ILambdaContext context)
    {
        if (input.Nights <= 0 || input.Rate < 0)
            throw new ArgumentOutOfRangeException(
                nameof(input), "Invalid stay.");

        decimal total = input.Nights * input.Rate;
        if (input.Nights >= 7) total *= 0.90m;

        context.Logger.LogInformation($"Quote for {input.Nights} nights");
        return new QuoteResponse(input.Nights, decimal.Round(total, 2));
    }
}
