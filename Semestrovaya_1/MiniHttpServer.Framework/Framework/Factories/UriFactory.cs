using MiniHttpServer.Framework.Framework.Configuration;

namespace MiniHttpServer.Framework.Framework.Factories;

public static class UriFactory
{
    public static string CreateUri(ServerSettings serverSettings)
    {
        var uriBuilder = new UriBuilder
        {
            Scheme = "http",
            Host = "localhost",
            Port = serverSettings.Port
        };

        return uriBuilder.Uri
            .ToString()
            .Replace("localhost", serverSettings.Host);
    }
}