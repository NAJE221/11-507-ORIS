namespace VikingIsland.Core.Enums.MessageTypes;

public enum ServerMessageType
{
    PlayerIdAssigned,

    AxeTaken,
    TileTaken,
    DrakkarTaken,
    ShieldChanged,
    TurnChanged,
    GameFinished,

    PlayerJoined,
    ChatMessage,

    GameStarted,

    ActionRejected,
}