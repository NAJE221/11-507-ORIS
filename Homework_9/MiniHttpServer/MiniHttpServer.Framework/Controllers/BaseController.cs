using System.Net;
using MiniHttpServer.Framework.Abstractions;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController(
    HttpListenerContext context, 
    IResourceService resourceService)
{
    protected readonly HttpListenerContext Context = context;
    protected readonly IResourceService ResourceService = resourceService;
    
    protected Task Html(string text) 
        => new HtmlResult(text).ExecuteAsync(Context);

    protected Task Json<T>(T model) 
        => new JsonResult<T>(model).ExecuteAsync(Context);
    
    protected Task File(string filePath)
        => new FileResult(filePath , ResourceService).ExecuteAsync(Context); 
}

