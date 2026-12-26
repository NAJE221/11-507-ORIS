using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Mappers;

public static class HexCellMapping
{
    public static readonly Dictionary<SubTypeHexCell, SubTypeHexCell> ToDefault = new()
    {
        [SubTypeHexCell.HomeColor] = SubTypeHexCell.HomeDefault,
        [SubTypeHexCell.TowerColor] = SubTypeHexCell.TowerDefault,
        [SubTypeHexCell.CastleColor] = SubTypeHexCell.CastleDefault
    };
}