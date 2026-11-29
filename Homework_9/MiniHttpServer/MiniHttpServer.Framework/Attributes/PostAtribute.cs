namespace MiniHttpServer.Framework.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class PostAttribute(string route) : HttpMethodAttribute
{
    public string Route { get; } = route;
}