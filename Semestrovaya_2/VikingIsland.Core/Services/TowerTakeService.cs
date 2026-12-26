using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Extensions;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Services;

public class TowerTakeService(HexSearchService hexSearchService)
{
    public void TakeTowers(HexTail hex, PlayerObject player, TurnResult turn)
    {
        var heroes = hexSearchService.GetConnectedHeroes(hex, player.Id);
        var towers = hexSearchService.GetConnectedObjects(heroes, SubTypeHexCell.TowerColor);

        for (var i = 0; i < towers.Count; i++)
        {
            for (var j = i + 1; j < towers.Count; j++)
            {
                var first = towers[i];
                var second = towers[j];
                var pair = TowerPair.Create(first, second);

                if (first.Remaining <= 0 ||
                    second.Remaining <= 0 ||
                    !player.CapturedTowerPairs.Add(pair))
                    continue;

                TakeFromTower(first, player, turn);
                TakeFromTower(second, player, turn);
            }
        }
    }

    private static void TakeFromTower(HexTail tower, PlayerObject player, TurnResult turn)
    {
        if (--tower.Remaining == 0)
        {
            tower.ChangeType(
                SubTypeHexCell.TowerDefault);
        }

        player.Inventory.AddResources(ResourceType.Tower);
        turn.Rewards.Add(ResourceType.Tower);
        turn.ChangedCells.Add(tower);
    }
}