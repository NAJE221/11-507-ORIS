using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Extensions.HexCell;

public static class HexCellExtensions
{
    public static bool CanPlaceHero(this SubTypeHexCell type) => type switch
    {
        SubTypeHexCell.ForestMore or SubTypeHexCell.ForestOne
            or SubTypeHexCell.SheepMore or SubTypeHexCell.SheepOne
            or SubTypeHexCell.GoldenMore or SubTypeHexCell.GoldenOne
            or SubTypeHexCell.KnightMore or SubTypeHexCell.KnightOne => true,

        _ => false 
    };
}