namespace MiniHttpServer.Framework.Framework.Configuration.Attributes;

public class EnvironmentVariableAttribute(string value) : Attribute
{
    public string Value { get; set; } = value;
}