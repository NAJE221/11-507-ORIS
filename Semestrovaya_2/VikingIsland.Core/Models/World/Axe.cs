using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Models.World;

public class Axe(
    SubTypeHexCell subTypeHexCell,
    int score,
    int requiredAxes,
    int column,
    int row)
    : HexTail(subTypeHexCell, column, row, 1)
{
    public override HexCellType TypeHexCell { get; } = HexCellType.Axe;

    public int Score { get; } = score;

    public int RequiredAxes { get; } = requiredAxes;
}