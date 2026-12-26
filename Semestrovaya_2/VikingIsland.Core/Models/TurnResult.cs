using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.Models;

public class TurnResult
{
    public HashSet<HexTail> ChangedCells { get; } = [];
    public List<ResourceType> Rewards { get; } = [];
}