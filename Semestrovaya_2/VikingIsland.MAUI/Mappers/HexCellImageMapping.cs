using VikingIsland.Core.Enums.Fjord;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.Shield;

namespace VikingIsland.MAUI.Mappers;

public class HexCellImageMapping
{
    public static string Map(SubTypeHexCell cellType)
    {
        return cellType switch
        {
            SubTypeHexCell.ForestMore => "forest_more.png",
            SubTypeHexCell.ForestOne => "forest_one.png",

            SubTypeHexCell.SheepMore => "sheep_more.png",
            SubTypeHexCell.SheepOne => "sheep_one.png",

            SubTypeHexCell.GoldenMore => "golden_more.png",
            SubTypeHexCell.GoldenOne => "golden_one.png",

            SubTypeHexCell.KnightMore => "knight_more.png",
            SubTypeHexCell.KnightOne => "knight_one.png",

            SubTypeHexCell.HomeColor => "home_color.png",
            SubTypeHexCell.HomeDefault => "home_default.png",

            SubTypeHexCell.TowerColor => "tower_color.png",
            SubTypeHexCell.TowerDefault => "tower_default.png",

            SubTypeHexCell.CastleColor => "castle_color.png",
            SubTypeHexCell.CastleDefault => "castle_default.png",
            
            SubTypeHexCell.Water => "water_tail.png",
            
            SubTypeHexCell.DrakkarForest => "drakkar_forest.png",
            SubTypeHexCell.DrakkarGolden => "drakkar_golden.png",
            SubTypeHexCell.DrakkarSheep => "drakkar_sheep.png",
            SubTypeHexCell.DrakkarCastle => "drakkar_castle.png",
            SubTypeHexCell.DrakkarHome => "drakkar_home.png",
            SubTypeHexCell.DrakkarTower => "drakkar_tower.png",
            
            SubTypeHexCell.Axe3Score => "axes_3score.png",
            SubTypeHexCell.Axe6Score => "axes_6score.png",
            SubTypeHexCell.Axe10Score => "axes_10score.png",
            SubTypeHexCell.Axe15Score => "axes_15score.png",
            SubTypeHexCell.Axe21Score => "axes_21score.png",
            SubTypeHexCell.AxeDefault => "axes_default.png",
            
            SubTypeHexCell.TileEmpty => "tile_empty.png",
            SubTypeHexCell.TileGrassRocks => "tile_grass_rocks.png",

            _ => throw new ArgumentOutOfRangeException(nameof(cellType))
        };
    }

    public static string Map(FjordBuildingType cellType)
    {
        return cellType switch
        {
            FjordBuildingType.Port => "port.png",
            FjordBuildingType.Altar => "altar.png",
            FjordBuildingType.JarlCastle => "castle_yarl.png",
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public static string Map(ShieldType shieldType)
    {
       return shieldType switch
       {
           ShieldType.DoubleResource => "shield_double_resource.png",
           ShieldType.DoubleViking => "shield_doable_heroes.png",
           ShieldType.OccupiedCell => "shield_snake_case.png",
           ShieldType.Closed => "shield_closed.png",
           _ => throw new ArgumentOutOfRangeException()
       }; 
    }
        

}