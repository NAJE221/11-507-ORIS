using System.Text.Json.Serialization;
using MiniHttpServer.Framework.Framework.Configuration.Attributes;

namespace MiniHttpServer.Configuration;

public class DbSettings
{
    [EnvironmentVariable("DB_HOST")]
    public string Host { get; set; } = string.Empty;
    
    [EnvironmentVariable("DB_PORT")]
    public int Port { get; set; } = 5432;
    
    [EnvironmentVariable("DB_USERNAME")]
    public string Username { get; set; } = string.Empty;
    
    [EnvironmentVariable("DB_PASSWORD")]
    public string Password { get; set; } = string.Empty;
    
    [EnvironmentVariable("DB_DATABASE")]
    public string DataBase { get; set; } = string.Empty;

    [JsonIgnore]
    public string ConnectionString
        => $"Host={Host};Port={Port};Username={Username};Password={Password};Database={DataBase}";
}
