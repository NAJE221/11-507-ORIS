using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Drakkar;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Models.World;

public class Drakkar(
    SubTypeHexCell subTypeHexCell,
    DrakkarBonus bonus,
    int remaining = 0)
    : HexTail(subTypeHexCell , 0, 0, remaining)
{
    public override HexCellType TypeHexCell { get; } = HexCellType.Drakkar;
    public DrakkarBonus Bonus { get; } = bonus;
    public int Count { get; } = remaining;

    public bool IsCompleted { get; set; } = false;
}