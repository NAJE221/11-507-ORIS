using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.TakeResult;

namespace VikingIsland.Core.DTOs.Take.TakeDrakkar;

public record TakeDrakkarDto(
    DrakkarTakeResult Result,
    string PlayerId,
    SubTypeHexCell? TakenDrakkarType,
    DrakkarChangedDto? DrakkarChangedDto);
