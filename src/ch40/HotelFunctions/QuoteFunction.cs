using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace HotelFunctions;

public class QuoteFunction(ILogger<QuoteFunction> logger)
{
    [Function("Quote")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        string? text = req.Query["nights"];
        if (!int.TryParse(text, out int nights) || nights <= 0 || nights > 365)
            return new BadRequestObjectResult(
                "Provide nights between 1 and 365.");

        decimal total = nights * 125m;
        if (nights >= 7) total *= 0.90m;

        logger.LogInformation("Quote requested for {Nights} nights", nights);
        return new OkObjectResult(
            new { nights, total = decimal.Round(total, 2) });
    }
}
