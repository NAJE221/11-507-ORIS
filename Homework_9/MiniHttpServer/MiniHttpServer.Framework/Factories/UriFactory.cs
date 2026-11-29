using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Framework.Factories;

public static class UriFactory
{
    public static UriBuilder CreateUri(ServerSettings serverSettings)
    {
        UriBuilder uriBuilder = new()
        {
            Scheme = "http",
            Host = serverSettings.Host,
            Port = serverSettings.Port,
        };

        return uriBuilder;
    }
}