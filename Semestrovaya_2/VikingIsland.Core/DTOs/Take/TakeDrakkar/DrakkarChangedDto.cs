using VikingIsland.Core.Enums.Hex;

namespace VikingIsland.Core.DTOs.Take.TakeDrakkar;

public record DrakkarChangedDto(
    int Column,
    int Row,
    SubTypeHexCell NewType,
    int Remaining);