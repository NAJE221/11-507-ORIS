using VikingIsland.Core.Abstractions;

namespace VikingIsland.Core.Models.World;

public record struct TowerPair(
    int FirstColumn,
    int FirstRow,
    int SecondColumn,
    int SecondRow)
{
    public static TowerPair Create(HexTail a, HexTail b)
    {
        var aFirst = a.Column < b.Column ||
                     (a.Column == b.Column && a.Row < b.Row);

        return aFirst
            ? new TowerPair(a.Column, a.Row, b.Column, b.Row)
            : new TowerPair(b.Column, b.Row, a.Column, a.Row);
    }
}