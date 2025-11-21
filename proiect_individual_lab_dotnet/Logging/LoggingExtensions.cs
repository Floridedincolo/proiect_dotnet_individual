using Microsoft.Extensions.Logging;
using proiect_individual_lab_dotnet.Models;
using proiect_individual_lab_dotnet.Logging;
using System.Diagnostics;

namespace proiect_individual_lab_dotnet.Logging
{
    public static class LoggingExtensions
    {
        public static void ProductCreationStarted(this ILogger logger, ProductCreationMetrics metrics)
        {
            metrics.TotalDuration = TimeSpan.Zero;
            metrics.ValidationDuration = TimeSpan.Zero;
            metrics.DatabaseSaveDuration = TimeSpan.Zero;
            metrics.Success = false;

            logger.LogInformation(LogEvents.ProductCreationStarted,
                "Product creation started {@Metrics}", metrics);
        }

        public static void ProductValidationFailed(this ILogger logger, ProductCreationMetrics metrics, string reason)
        {
            metrics.ErrorReason = reason;
            metrics.Success = false;

            logger.LogWarning(LogEvents.ProductValidationFailed,
                "Product validation failed {@Metrics}", metrics);
        }

        public static void ProductCreated(this ILogger logger, ProductCreationMetrics metrics)
        {
            metrics.Success = true;
            logger.LogInformation(LogEvents.ProductCreationCompleted,
                "Product creation completed {@Metrics}", metrics);
        }

        public static void DatabaseOperationStarted(this ILogger logger, string productName)
        {
            logger.LogInformation(LogEvents.DatabaseOperationStarted, "Database operation started for {ProductName}", productName);
        }

        public static void DatabaseOperationCompleted(this ILogger logger, string productName)
        {
            logger.LogInformation(LogEvents.DatabaseOperationCompleted, "Database operation completed for {ProductName}", productName);
        }
    }
}