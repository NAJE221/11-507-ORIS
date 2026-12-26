using VikingIsland.Core.Enums.Fjord;

namespace VikingIsland.Core.Models.Fjord;

public class FjordBuilding(
    FjordBuildingType type,
    int column,
    int row)
{
    public FjordBuildingType Type { get; } = type;

    public int Column { get; } = column;

    public int Row { get; } = row;
}