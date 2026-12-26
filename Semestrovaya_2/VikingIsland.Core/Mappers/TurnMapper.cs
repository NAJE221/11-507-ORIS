using VikingIsland.Core.DTOs.Take.TakeTile;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.Core.Mappers;

public static class TurnMapper
{
    public static TakeTileDto ToDto(
        GameSession session,
        PlayerObject player,
        TakeResult result,
        TurnResult turn)
    {
        var changes = turn.ChangedCells
            .Select(cell => new TileChangedDto(
                cell.Column,
                cell.Row,
                cell.SubTypeHexCell,
                cell.Remaining,
                session.Players
                    .Where(p => cell.Occupants.Contains(p.Id)) 
                    .Select(p => new HeroDto(p.Id, p.Color))
                    .ToList()))
            .ToList();

        return new TakeTileDto(
            result, 
            player.RemainingHeroes, 
            player.Id, 
            turn.Rewards, 
            changes);
    }
}