using VikingIsland.Core.Enums.Shield;

namespace VikingIsland.Core.DTOs.Shield;

public record ShieldChangedDto(
    string PlayerId,
    Dictionary<ShieldType, bool> Shields);