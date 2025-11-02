using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace proiect_individual_lab_dotnet.Middleware
{
    public class CorrelationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationMiddleware> _logger;

        public CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Generează un CorrelationId
            var correlationId = Guid.NewGuid().ToString();
            context.Items["CorrelationId"] = correlationId;

            _logger.LogInformation("Starting operation with CorrelationId: {CorrelationId}", correlationId);

            await _next(context); // apelează următorul middleware

            _logger.LogInformation("Ending operation with CorrelationId: {CorrelationId}", correlationId);
        }
    }
}