using Polly;
using Polly.Extensions.Http;

namespace ClientService.Polly
{
    public static class PollyConfig
    {
        public static IAsyncPolicy<HttpResponseMessage> RetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    new[]
                    {
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(3),
                TimeSpan.FromSeconds(5),
                    },
                    (outcome, waitingTime, retryCount, context) =>
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Polly Retry {retryCount} at {DateTime.Now}, waiting {waitingTime.TotalSeconds} sec");
                        Console.ResetColor();
                    });
        }


        public static IAsyncPolicy<HttpResponseMessage> CircleBreakPolicy()
        {
            return HttpPolicyExtensions.HandleTransientHttpError()
                .CircuitBreakerAsync(3, TimeSpan.FromSeconds(15));
        }
    }
}
