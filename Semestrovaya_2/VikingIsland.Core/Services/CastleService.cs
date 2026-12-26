using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;


namespace VikingIsland.Core.Services;

public class CastleService(HexSearchService hexSearchService)
{
    public void TakeCastle(HexTail hex, 
        PlayerObject player,
        TurnResult result)
    {
        var heroes = hexSearchService.GetConnectedHeroes(hex, player.Id);
        var castles = hexSearchService.GetConnectedObjects(
            heroes, SubTypeHexCell.CastleColor);
        var currentReward = heroes.Count / 4;
        
        foreach (var castle in castles)
        {
            var key = (castle.Column, castle.Row);

            var previousReward = player.CapturedCastles.GetValueOrDefault(key);
            

            var newReward = currentReward - previousReward;
            
            if(newReward <= 0)
                continue;
            
            if(castle.Remaining < newReward)
                newReward = castle.Remaining;
            
            castle.Remaining -= newReward;

            if (castle.Remaining == 0)
                castle.ChangeType(SubTypeHexCell.CastleDefault);
            

            for (var i = 0; i < newReward; i++)
            {
                player.Inventory.AddResources(ResourceType.Castle);
                result.Rewards.Add(ResourceType.Castle);
            }
                

            player.CapturedCastles[key] = currentReward;
            result.ChangedCells.Add(castle);
        }
    }
}