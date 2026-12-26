using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.DTOs.Take.TakeAxe;

public record AxeChangedDto(
    int Column,
    int Row,
    SubTypeHexCell NewType);