namespace MiniHttpServer;

internal static class Constants
{
    private static readonly string Root = Directory.GetCurrentDirectory();

    public static readonly string Pages = Path.Combine(Root, "static", "pages");
    public static readonly string Templates = Path.Combine(Root, "static", "templates");

    public static readonly string GridCardsTemplate = Path.Combine(Templates, "grid-cards-template.txt");
    public static readonly string CountResultTemplate = Path.Combine(Templates, "count-results-template.txt");
    public static readonly string CardModalTemplate = Path.Combine(Templates,"card-modal.txt");
    
    public const string EnvironmentVariableName = "APP_ENV";
    
    public const string LocalSettingsFile = "settings.local.json";
    
    public const string DbSectionName = "DatabaseServerSettings";
    public const string ServerSectionName = "ServerSettings";
}