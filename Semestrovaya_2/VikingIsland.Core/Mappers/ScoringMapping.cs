using VikingIsland.Core.Enums.Drakkar;
using VikingIsland.Core.Enums.Fjord;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Mappers;

public static class ScoringMapping
{
    public const int UnbuiltDrakkarPenalty = -5;
    public static readonly IReadOnlyDictionary<ResourceType, int> ResourceBasePoints =
        new Dictionary<ResourceType, int>
        {
            [ResourceType.Forest] = 1,
            [ResourceType.Home] = 1,
            [ResourceType.Tower] = 2,
            [ResourceType.Castle] = 4,
            [ResourceType.Sheep] = 1,
            [ResourceType.Golden] = 2
        };

    public static readonly IReadOnlyDictionary<SubTypeHexCell, ResourceType> DrakkarBonusResource =
        new Dictionary<SubTypeHexCell, ResourceType>
        {
            [SubTypeHexCell.DrakkarCastle] = ResourceType.Castle,
            [SubTypeHexCell.DrakkarHome] = ResourceType.Home,
            [SubTypeHexCell.DrakkarTower] = ResourceType.Castle,
            [SubTypeHexCell.DrakkarGolden] = ResourceType.Golden,
            [SubTypeHexCell.DrakkarForest] = ResourceType.Forest,
            [SubTypeHexCell.DrakkarSheep] = ResourceType.Sheep
        };

    public static readonly IReadOnlyDictionary<SubTypeHexCell, int> DrakkarBonusPerResource =
        new Dictionary<SubTypeHexCell, int>
        {
            [SubTypeHexCell.DrakkarCastle] = 3,
            [SubTypeHexCell.DrakkarHome] = 1,
            [SubTypeHexCell.DrakkarTower] = 2,
            [SubTypeHexCell.DrakkarGolden] = 2,
            [SubTypeHexCell.DrakkarForest] = 1,
            [SubTypeHexCell.DrakkarSheep] = 1
        };

    public static readonly IReadOnlyDictionary<DrakkarBonus, List<ResourceType>> DrakkarRequirements =
        new Dictionary<DrakkarBonus, List<ResourceType>>
        {
            [DrakkarBonus.Forest] = [ResourceType.Axe, ResourceType.Axe, ResourceType.Forest],
            [DrakkarBonus.Sheep] = [ResourceType.Axe, ResourceType.Axe, ResourceType.Sheep],
            [DrakkarBonus.Gold] = [ResourceType.Axe, ResourceType.Forest, ResourceType.Golden],
            [DrakkarBonus.Home] = [ResourceType.Axe, ResourceType.Axe, ResourceType.Axe],
            [DrakkarBonus.Tower] = [ResourceType.Sheep, ResourceType.Sheep, ResourceType.Golden],
            [DrakkarBonus.Castle] = [ResourceType.Sheep, ResourceType.Sheep, ResourceType.Axe]
        };

    public static readonly IReadOnlyDictionary<FjordBuildingType, int> BuildingPoints =
        new Dictionary<FjordBuildingType, int>
        {
            [FjordBuildingType.JarlCastle] = 9,
            [FjordBuildingType.Port] = 5,
            [FjordBuildingType.Altar] = 7
        };

    public static readonly IReadOnlyDictionary<FjordBuildingType, List<ResourceType>> BuildingRequirements =
        new Dictionary<FjordBuildingType, List<ResourceType>>
        {
            [FjordBuildingType.Altar] = [
                ResourceType.Home, ResourceType.Home, 
                ResourceType.Tower,  
                ResourceType.Axe],
            
            [FjordBuildingType.Port] = [ResourceType.Home, ResourceType.Axe, ResourceType.Golden],
            [FjordBuildingType.JarlCastle] = [
                ResourceType.Forest, 
                ResourceType.Castle, 
                ResourceType.Tower, 
                ResourceType.Tower, 
                ResourceType.Home]
        };
}