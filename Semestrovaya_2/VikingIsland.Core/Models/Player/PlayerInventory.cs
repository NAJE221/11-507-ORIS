using System.Text.Json.Serialization;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Models.Player;

public class PlayerInventory
{
    [JsonInclude]
    private Dictionary<ResourceType, int> Resources { get; } = new();
    
    
    [JsonInclude]
    public List<Drakkar> Drakkars { get; } = [];
    

    public void AddResources(ResourceType resourceType)
    {
        if(!Resources.TryAdd(resourceType, 1))
            Resources[resourceType]++;
    }
    
    public int GetCount(ResourceType resourceType)
        => Resources.GetValueOrDefault(resourceType, 0);
}