using System.Text.Json.Serialization;
using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Player;
using VikingIsland.Core.Models.Player;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Models;

public class GameSession(
    List<HexTail> hexes,
    Stack<Drakkar> drakkars,
    PlayerObject[] players,
    LinkedList<ColorPlayer> queuePlayerColor)
{
    public List<HexTail> Hexes { get; } = hexes;
    
    [JsonIgnore]
    public bool ExtraHeroPlacedThisTurn { get; set; }
    
    public Stack<Drakkar> Drakkars { get; } = drakkars;
    public PlayerObject[] Players { get; } = players;
    
    public LinkedList<ColorPlayer> QueuePlayerColor { get; } = queuePlayerColor;
    
    [JsonIgnore]
    public bool HeroMovedThisTurn { get; set; }
    
    [JsonIgnore]
    public bool DrakkarTakenThisTurn  { get; set; }

    [JsonIgnore]
    public LinkedListNode<ColorPlayer>? CurrentPlayerColor { get; set; } = queuePlayerColor.First;

    public PlayerObject? GetCurrentPlayer()
    {
        var color = CurrentPlayerColor?.Value;
        return color is null ? null : Players.FirstOrDefault(p => p.Color == color);
    }

    public bool MoveNextPlayer()
    {
        var wrappedToStart = CurrentPlayerColor?.Next is null;
        CurrentPlayerColor = CurrentPlayerColor?.Next ?? QueuePlayerColor.First;
        ExtraHeroPlacedThisTurn = false;
        HeroMovedThisTurn = false;
        DrakkarTakenThisTurn = false;

        if (wrappedToStart && Players.All(p => p.RemainingHeroes <= 0))
            return true;

        return false;
    }
    
    
    public bool IsCurrentPlayer(ColorPlayer color) 
        => CurrentPlayerColor.Value == color;
}

