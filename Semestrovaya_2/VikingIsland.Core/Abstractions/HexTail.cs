using System.Text.Json.Serialization;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Abstractions;

[JsonDerivedType(typeof(HexCell), "cell")]
[JsonDerivedType(typeof(Drakkar), "drakkar")]
[JsonDerivedType(typeof(Axe), "axe")]
public abstract class HexTail(
    SubTypeHexCell subTypeHexCell,
    int column,
    int row,
    int remaining)
{
    public abstract HexCellType TypeHexCell { get; }
    public SubTypeHexCell SubTypeHexCell { get; set; } = subTypeHexCell;

    public int Column { get; set; } = column;

    public int Row { get; set; } = row;

    public HashSet<string> Occupants { get; } = [];

    [JsonIgnore]
    public List<HexTail> Neighbors { get; } = [];

    public int Remaining { get; set; } = remaining;

    public string? Image { get; set; }

    public void ChangeType(SubTypeHexCell type)
    {
        SubTypeHexCell = type;
    }
}