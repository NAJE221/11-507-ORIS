using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Mappers;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.Core.Services;

public class HomeTakeService
{
    public void TakeHome(
        HexTail home,
        PlayerObject player,
        TurnResult result)
    {
        if (home.Remaining <= 0 ||
            !ResourceMapping.Map.TryGetValue(home.SubTypeHexCell, out var resource))
            return;
        
        if (--home.Remaining == 0)
        {
            home.SubTypeHexCell = SubTypeHexCell.HomeDefault; ;
        }
            
        player.Inventory.AddResources(resource);
        result.Rewards.Add(resource);
        result.ChangedCells.Add(home);
    }
}