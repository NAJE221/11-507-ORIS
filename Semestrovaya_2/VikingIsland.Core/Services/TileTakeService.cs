using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.Shield;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Extensions;
using VikingIsland.Core.Extensions.HexCell;
using VikingIsland.Core.Mappers;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.Core.Services;

public class TileTakeService(
    HomeTakeService homeTakeService,
    TowerTakeService towerTakeService,
    CastleService castleService)
{
    private readonly SubTypeHexCell[] _drakkars =
    [
        SubTypeHexCell.DrakkarCastle,
        SubTypeHexCell.DrakkarHome,
        SubTypeHexCell.DrakkarTower,
        SubTypeHexCell.DrakkarGolden,
        SubTypeHexCell.DrakkarForest,
        SubTypeHexCell.DrakkarSheep
    ];

    public (TakeResult Result, TurnResult Turn) Take(
        GameSession session,
        HexTail hex,
        PlayerObject player)
    {
        var turn = new TurnResult();

        var hasDoubleViking = IsShieldEnabled(player, ShieldType.DoubleViking);
        var canUseExtraHero = hasDoubleViking && !session.ExtraHeroPlacedThisTurn;

        if (player.Color != session.CurrentPlayerColor!.Value
            || (session.HeroMovedThisTurn && !canUseExtraHero)
            || !hex.SubTypeHexCell.CanPlaceHero())
        {
            return (TakeResult.NotAvailable, turn);
        }

        var result = PlaceHero(session, hex, player, turn);

        if (result != TakeResult.Success)
            return (result, turn);

        if (!session.HeroMovedThisTurn)
        {
            session.HeroMovedThisTurn = true;
        }
        else if (canUseExtraHero)
        {
            session.ExtraHeroPlacedThisTurn = true;
        }

        foreach (var home in hex.Neighbors.Where(n => n.SubTypeHexCell == SubTypeHexCell.HomeColor))
            homeTakeService.TakeHome(home, player, turn);

        towerTakeService.TakeTowers(hex, player, turn);
        castleService.TakeCastle(hex, player, turn);

        if (IsShieldEnabled(player, ShieldType.DoubleResource) && turn.Rewards.Count > 0)
        {
            var count = turn.Rewards.Count;

            for (var i = 0; i < count; i++)
            {
                var reward = turn.Rewards[i];
                player.Inventory.AddResources(reward);
                turn.Rewards.Add(reward);
            }
        }

        return (TakeResult.Success, turn);
    }

    private TakeResult PlaceHero(
        GameSession session,
        HexTail hex,
        PlayerObject player,
        TurnResult turn)
    {
        const int heroesToSpend = 1;

        if (player.RemainingHeroes < heroesToSpend)
            return TakeResult.NoHeroesLeft;

        var isFirstMove = session.Hexes.All(h => h.Occupants.Count == 0);

        var isAllowed = isFirstMove
            ? hex.Neighbors.Any(n => _drakkars.Contains(n.SubTypeHexCell))
            : hex.Neighbors.Any(n => n.Occupants.Count > 0);

        if (!isAllowed)
            return TakeResult.NotAvailable;

        // С OccupiedCell разрешаем встать даже на тайл, где уже стоит свой или чужой викинг
        var canEnterOccupied = IsShieldEnabled(player, ShieldType.OccupiedCell);

        if (hex.Occupants.Contains(player.Id) && !canEnterOccupied)
            return TakeResult.Occupied;

        if (hex.Occupants.Count > 0 && !canEnterOccupied)
            return TakeResult.Occupied;

        player.RemainingHeroes -= heroesToSpend;

        hex.Occupants.Add(player.Id);
        turn.ChangedCells.Add(hex);

        if (ResourceMapping.Map.TryGetValue(hex.SubTypeHexCell, out var resource))
        {
            player.Inventory.AddResources(resource);
            turn.Rewards.Add(resource);
        }

        return TakeResult.Success;
    }

    private static bool IsShieldEnabled(PlayerObject player, ShieldType type)
        => player.Shields.TryGetValue(type, out var enabled) && enabled;
}