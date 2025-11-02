using proiect_individual_lab_dotnet.Models;

namespace proiect_individual_lab_dotnet.Logging
{
    public static class LogEvents
    {
        public const int ProductCreationStarted = 2001;
        public const int ProductValidationFailed = 2002;
        public const int ProductCreationCompleted = 2003;
        public const int DatabaseOperationStarted = 2004;
        public const int DatabaseOperationCompleted = 2005;
        public const int CacheOperationPerformed = 2006;
        public const int SKUValidationPerformed = 2007;
        public const int StockValidationPerformed = 2008;
    }

    public class ProductCreationMetrics
    {
        public string OperationId { get; set; } = default!;
        public string ProductName { get; set; } = default!;
        public string SKU { get; set; } = default!;
        public ProductCategory Category { get; set; }
        public TimeSpan ValidationDuration { get; set; }
        public TimeSpan DatabaseSaveDuration { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public bool Success { get; set; }
        public string? ErrorReason { get; set; }
    }
}