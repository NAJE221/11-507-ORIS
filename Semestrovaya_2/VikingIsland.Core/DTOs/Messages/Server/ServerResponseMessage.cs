using VikingIsland.Core.Enums.MessageTypes;

namespace VikingIsland.Core.DTOs.Messages.Server;

public record ServerResponseMessage(
    ServerMessageType Type,
    object Data);