using VikingIsland.Core.Enums.MessageTypes;

namespace VikingIsland.Core.DTOs.Messages.Client;

public record ClientRequestMessage(
    ClientMessageType Type,
    object? Data);