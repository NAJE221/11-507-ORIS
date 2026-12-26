using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Models;

public class HexCell(
    SubTypeHexCell SubTypeHexCell,
    int column,
    int row,
    int remaining)
    : HexTail(SubTypeHexCell, column, row, remaining)
{
    public override HexCellType TypeHexCell { get; } = HexCellType.Tail;
}