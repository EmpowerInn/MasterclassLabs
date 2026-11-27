using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace HotelFunctions;

public class NightlyAudit(ILogger<NightlyAudit> logger)
{
    // 02:00:00 UTC every day
    [Function("NightlyAudit")]
    public void Run(
        [TimerTrigger("0 0 2 * * *", RunOnStartup = false)] TimerInfo timer)
    {
        logger.LogInformation("Night audit started at {Time:u}",
            DateTime.UtcNow);
        if (timer.ScheduleStatus is not null)
            logger.LogInformation("Next run: {Next:u}",
                timer.ScheduleStatus.Next);
    }
}
