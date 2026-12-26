using VikingIsland.Core.Enums.Player;

namespace VikingIsland.Core.DTOs.Turn;

public record TurnChangedDto(
    string CurrentPlayerId,
    string CurrentPlayerName,
    ColorPlayer CurrentColor);