using System.ComponentModel;
using ModelContextProtocol.Server;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    List<Component> listComponents = new List<Component>
    {
        new Component { CodApp = "APP01", ComponentName = "LoginService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP01", ComponentName = "UserRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP01", ComponentName = "AuthController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP02", ComponentName = "NotificationService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP02", ComponentName = "EmailAdapter", ComponentType = "Integration", IsObsolete = true },
        new Component { CodApp = "APP02", ComponentName = "SmsAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP03", ComponentName = "BookingController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP03", ComponentName = "BookingService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP03", ComponentName = "BookingRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP04", ComponentName = "PatientController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP04", ComponentName = "PatientService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP04", ComponentName = "PatientRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP05", ComponentName = "ReportGenerator", ComponentType = "Backend", IsObsolete = true },
        new Component { CodApp = "APP05", ComponentName = "PdfAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP05", ComponentName = "ExcelAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP06", ComponentName = "InventoryController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP06", ComponentName = "InventoryService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP06", ComponentName = "InventoryRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP07", ComponentName = "PaymentGateway", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP07", ComponentName = "PaymentController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP07", ComponentName = "PaymentService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP08", ComponentName = "AuditService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP08", ComponentName = "AuditRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP08", ComponentName = "AuditController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP09", ComponentName = "CacheProvider", ComponentType = "Infrastructure", IsObsolete = false },
        new Component { CodApp = "APP09", ComponentName = "RedisAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP09", ComponentName = "MemoryCache", ComponentType = "Infrastructure", IsObsolete = true },
        new Component { CodApp = "APP10", ComponentName = "FileStorageService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP10", ComponentName = "BlobAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP10", ComponentName = "LocalFileAdapter", ComponentType = "Integration", IsObsolete = true },
        new Component { CodApp = "APP11", ComponentName = "ScheduleController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP11", ComponentName = "ScheduleService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP11", ComponentName = "ScheduleRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP12", ComponentName = "MetricsCollector", ComponentType = "Infrastructure", IsObsolete = false },
        new Component { CodApp = "APP12", ComponentName = "PrometheusAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP12", ComponentName = "GrafanaDashboard", ComponentType = "Frontend", IsObsolete = false },
        new Component { CodApp = "APP13", ComponentName = "UserProfileController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP13", ComponentName = "UserProfileService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP13", ComponentName = "UserProfileRepository", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP14", ComponentName = "GeoLocationService", ComponentType = "Backend", IsObsolete = false },
        new Component { CodApp = "APP14", ComponentName = "MapsAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP14", ComponentName = "LocationController", ComponentType = "API", IsObsolete = false },
        new Component { CodApp = "APP15", ComponentName = "LoggingService", ComponentType = "Infrastructure", IsObsolete = false },
        new Component { CodApp = "APP15", ComponentName = "SerilogAdapter", ComponentType = "Integration", IsObsolete = false },
        new Component { CodApp = "APP15", ComponentName = "LegacyLogger", ComponentType = "Infrastructure", IsObsolete = true }
    };
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Gets a components by application code.")]
    public List<Component> GetComponentsByCodApp(
        [Description("Application Code")] string codeApp = "")
    {
        return listComponents.Where(x => x.CodApp == codeApp).ToList();
    }
    [McpServerTool]
    [Description("Gets a obsolete flag components.")]
    public List<Component> GetComponentsByIsObsolete()
    {
        return listComponents.Where(x => x.IsObsolete == true).ToList();
    }      
}
internal class Component
{
    public string CodApp {get; set;} = "";
    public string ComponentName {get; set;} = "";
    public string ComponentType {get; set;} = "";
    public bool IsObsolete {get; set;} = true;
}
