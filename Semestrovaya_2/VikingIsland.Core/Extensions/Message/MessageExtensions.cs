using System.Text.Json;

namespace VikingIsland.Core.Extensions.Message;

public static class MessageExtensions
{
    public static T? GetData<T>(this object data)
    {
        return data is JsonElement element
            ? element.Deserialize<T>() 
            : default;
    }
}