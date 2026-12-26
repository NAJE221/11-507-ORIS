using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.TakeResult;

namespace VikingIsland.Core.DTOs.Take.TakeAxe;

public record TakeAxeDto(
    TakeResult Result,
    string PlayerId,
    int Score,
    SubTypeHexCell? TakenAxeType,
    AxeChangedDto? AxeChangedDto);