using VikingIsland.Core.Enums;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Mappers;

public static class ResourceMapping
{
    public static readonly Dictionary<SubTypeHexCell, ResourceType> Map = new()
    {
        [SubTypeHexCell.ForestMore] = ResourceType.Forest,
        [SubTypeHexCell.ForestOne] = ResourceType.Forest,

        [SubTypeHexCell.SheepMore] = ResourceType.Sheep,
        [SubTypeHexCell.SheepOne] = ResourceType.Sheep,

        [SubTypeHexCell.GoldenMore] = ResourceType.Golden,
        [SubTypeHexCell.GoldenOne] = ResourceType.Golden,

        [SubTypeHexCell.HomeColor] = ResourceType.Home,
        [SubTypeHexCell.HomeDefault] = ResourceType.Home,

        [SubTypeHexCell.TowerColor] = ResourceType.Tower,
        [SubTypeHexCell.TowerDefault] = ResourceType.Tower,

        [SubTypeHexCell.CastleColor] = ResourceType.Castle,
        [SubTypeHexCell.CastleDefault] = ResourceType.Castle,
            
        [SubTypeHexCell.KnightMore] = ResourceType.Axe,
        [SubTypeHexCell.KnightOne] = ResourceType.Axe,
    };
}