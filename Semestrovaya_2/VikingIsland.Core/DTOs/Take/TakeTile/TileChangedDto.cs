using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.DTOs.Take.TakeTile;

public record TileChangedDto(
    int Column,
    int Row,
    SubTypeHexCell NewType,
    int Remaining,
    List<HeroDto> Heroes);