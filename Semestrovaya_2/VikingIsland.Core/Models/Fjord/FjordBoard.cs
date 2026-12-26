using VikingIsland.Core.Abstractions;

namespace VikingIsland.Core.Models.Fjord;

public class FjordBoard(
    List<HexTail> hexes,
    List<FjordBuilding> buildings)
{
    public List<HexTail> Hexes { get; } = hexes;
    
    public List<FjordBuilding> Buildings { get; } = buildings;
}