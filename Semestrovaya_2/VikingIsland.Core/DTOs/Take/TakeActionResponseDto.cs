using VikingIsland.Core.DTOs.Take.TakeAxe;
using VikingIsland.Core.DTOs.Take.TakeDrakkar;
using VikingIsland.Core.DTOs.Take.TakeTile;

namespace VikingIsland.Core.DTOs.Take;

public record TakeActionResponseDto(
    TakeTileDto? TileResponse,
    TakeDrakkarDto? DrakkarResponse,
    TakeAxeDto? AxeResponse);