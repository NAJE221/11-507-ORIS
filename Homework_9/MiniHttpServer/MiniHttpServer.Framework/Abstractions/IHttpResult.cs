using System.Net;

namespace MiniHttpServer.Framework.Abstractions;

public interface IHttpResult
{
    public Task ExecuteAsync(HttpListenerContext context);
}