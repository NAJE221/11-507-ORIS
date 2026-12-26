using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.TakeResult;

namespace VikingIsland.Core.DTOs.Take.TakeTile;

public record TakeTileDto(
    TakeResult Result,
    int RemainingHeroes,
    string PlayerId,
    List<ResourceType> Rewards,
    List<TileChangedDto> Changes);