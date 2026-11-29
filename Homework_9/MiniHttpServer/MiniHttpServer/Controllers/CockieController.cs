using System.Net;
using MiniHttpServer.Framework.Abstractions;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;

namespace MiniHttpServer.Controllers;


[HttpController("authorize")]
public class CookieController(
    HttpListenerContext context,
    IResourceService resourceService) : BaseController(context , resourceService)
{
    [Get("set")]
    public async Task Set()
    {
        var cookie = new Cookie(
            "testCookie",
            "testValue",
            "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };
        
        Context.Response.Cookies.Add(cookie);

        await Html($"<h1>Cookie установлены</h1>");
    }
    
    [Get("get")]
    public async Task Get()
    {
        var value = Context.Request.Cookies["testCookie"]?.Value;
        
        if (value == null)
            await ResourceService.SendErrorPage(401, Context);

        await Json(new
        {
            Value = value
        });
    }
    
    [Get("delete")]
    public async Task Delete()
    {
        var cookie = new Cookie(
            "testCookie",
            "",
            "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(-1)
        };
        
        Context.Response.Cookies.Add(cookie);

        await Html("Cookie удалена");
    }
}