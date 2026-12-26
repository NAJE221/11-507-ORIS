using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.Core.Services;

public class DrakkarTakeService
{
    public (DrakkarTakeResult drakkarTakeResult, HexTail? newDrakkar) Take(
        HexTail drakkar,
        GameSession session,
        PlayerObject player)
    {
        if (session.DrakkarTakenThisTurn)
            return (DrakkarTakeResult.AlreadyTakenThisTurn , null);

        var subTypeDrakkar = drakkar.SubTypeHexCell;

        var oldDrakkar = session.Hexes.FirstOrDefault(d => d.SubTypeHexCell == subTypeDrakkar);
        
        if (!session.Drakkars.TryPop(out var newDrakkar))
            return (DrakkarTakeResult.NoDrakkarsAvailable , null);

        newDrakkar.Column = oldDrakkar!.Column;
        newDrakkar.Row = oldDrakkar.Row;
        
        session.Hexes.Remove(oldDrakkar);
        
        session.Hexes.Add(newDrakkar);
        player.Inventory.Drakkars.Add(newDrakkar);
        player.Inventory.AddResources(ResourceType.Drakkar);
        
        session.DrakkarTakenThisTurn = true;
        
        return (DrakkarTakeResult.Success , newDrakkar);
    }
}