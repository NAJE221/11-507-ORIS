using System.Net;
using MiniHttpServer.Framework.Abstractions;
using MiniHttpServer.Framework.Services;

namespace MiniHttpServer.Framework.Results;

public class FileResult(string filePath , IResourceService resourceService)
{
    public async Task ExecuteAsync(HttpListenerContext context)
    {
        var fileExist = await resourceService.ResolveFile(filePath , context);
        
        if(!fileExist)
            return;
        
        await HttpResponseService.FilePush(filePath , context);
    }
}