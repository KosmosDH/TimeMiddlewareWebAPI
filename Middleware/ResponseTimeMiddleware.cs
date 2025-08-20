using System.Diagnostics;

namespace TimeMiddlewareWebAPI.Middleware
{
    public class ResponseTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseTimeMiddleware> _logger;

        public ResponseTimeMiddleware(RequestDelegate next, ILogger<ResponseTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            await _next(context);
            stopwatch.Stop();
            long responseTime = stopwatch.ElapsedMilliseconds;

            if (responseTime > 500)
                _logger.LogWarning("Запрос занял более 500 мс");
            else
                _logger.LogInformation($"Запрос обработан за {responseTime} мс.");
        }
    }
}
