using VikingIsland.Core.Abstractions;
using VikingIsland.Core.DTOs.Score;
using VikingIsland.Core.Enums.Drakkar;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Mappers;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.Core.Services;

public class ScoreService
{
    private static readonly Dictionary<SubTypeHexCell, ResourceType> CellToResource = new()
    {
        [SubTypeHexCell.ForestMore] = ResourceType.Forest,
        [SubTypeHexCell.ForestOne] = ResourceType.Forest,
        [SubTypeHexCell.SheepMore] = ResourceType.Sheep,
        [SubTypeHexCell.SheepOne] = ResourceType.Sheep,
        [SubTypeHexCell.GoldenMore] = ResourceType.Golden,
        [SubTypeHexCell.GoldenOne] = ResourceType.Golden,
        [SubTypeHexCell.HomeColor] = ResourceType.Home,
        [SubTypeHexCell.HomeDefault] = ResourceType.Home,
        [SubTypeHexCell.TowerColor] = ResourceType.Tower,
        [SubTypeHexCell.TowerDefault] = ResourceType.Tower,
        [SubTypeHexCell.CastleColor] = ResourceType.Castle,
        [SubTypeHexCell.CastleDefault] = ResourceType.Castle,
        [SubTypeHexCell.KnightMore] = ResourceType.Axe,
        [SubTypeHexCell.KnightOne] = ResourceType.Axe,
        [SubTypeHexCell.Axe3Score] = ResourceType.Axe,
        [SubTypeHexCell.Axe6Score] = ResourceType.Axe,
        [SubTypeHexCell.Axe10Score] = ResourceType.Axe,
        [SubTypeHexCell.Axe15Score] = ResourceType.Axe,
        [SubTypeHexCell.Axe21Score] = ResourceType.Axe,
        [SubTypeHexCell.AxeDefault] = ResourceType.Axe
    };

    public GameFinishedDto CalculateResults(GameSession session)
    {
        var results = session.Players
            .Select(p => CalculatePlayer(p))
            .OrderByDescending(r => r.TotalScore)
            .ToList();

        return new GameFinishedDto(results);
    }

    public PlayerScoreDto CalculatePlayer(PlayerObject player)
    {
        var axeScore = player.Score;

        var resourceScore = ScoringMapping.ResourceBasePoints
            .Sum(kv => player.Inventory.GetCount(kv.Key) * kv.Value);

        var fjord = player.FjordBoard;
        var drakkarBonusScore = 0;
        var drakkarPenaltyScore = 0;

        var drakkarHexes = fjord.Hexes.Where(h =>
            ScoringMapping.DrakkarBonusResource.ContainsKey(h.SubTypeHexCell));

        foreach (var drakkarHex in drakkarHexes)
        {
            var bonus = MapDrakkarBonus(drakkarHex.SubTypeHexCell);
            var required = bonus is not null && ScoringMapping.DrakkarRequirements.TryGetValue(bonus.Value, out var req)
                ? req
                : null;

            if (required is not null && HasRequiredNeighbors(fjord.Hexes, drakkarHex.Column, drakkarHex.Row, required))
            {
                if (ScoringMapping.DrakkarBonusResource.TryGetValue(drakkarHex.SubTypeHexCell, out var resType) &&
                    ScoringMapping.DrakkarBonusPerResource.TryGetValue(drakkarHex.SubTypeHexCell, out var perRes))
                {
                    drakkarBonusScore += player.Inventory.GetCount(resType) * perRes;
                }
            }
            else
            {
                drakkarPenaltyScore += ScoringMapping.UnbuiltDrakkarPenalty;
            }
        }

        var buildingScore = 0;

        foreach (var building in fjord.Buildings)
        {
            if (!ScoringMapping.BuildingRequirements.TryGetValue(building.Type, out var req))
                continue;

            if (HasRequiredNeighbors(fjord.Hexes, building.Column, building.Row, req) &&
                ScoringMapping.BuildingPoints.TryGetValue(building.Type, out var points))
            {
                buildingScore += points;
            }
        }

        var total = axeScore + resourceScore + drakkarBonusScore + drakkarPenaltyScore + buildingScore;

        return new PlayerScoreDto(
            player.Id,
            player.Name,
            axeScore,
            resourceScore,
            drakkarBonusScore,
            drakkarPenaltyScore,
            buildingScore,
            total);
    }

    private static DrakkarBonus? MapDrakkarBonus(SubTypeHexCell type) => type switch
    {
        SubTypeHexCell.DrakkarCastle => DrakkarBonus.Castle,
        SubTypeHexCell.DrakkarHome => DrakkarBonus.Home,
        SubTypeHexCell.DrakkarTower => DrakkarBonus.Tower,
        SubTypeHexCell.DrakkarGolden => DrakkarBonus.Gold,
        SubTypeHexCell.DrakkarForest => DrakkarBonus.Forest,
        SubTypeHexCell.DrakkarSheep => DrakkarBonus.Sheep,
        _ => null
    };

    private static bool HasRequiredNeighbors(
        List<HexTail> fjordHexes,
        int column,
        int row,
        List<ResourceType> required)
    {
        var neighbors = GetNeighbors(fjordHexes, column, row);

        var available = neighbors
            .Where(h => CellToResource.ContainsKey(h.SubTypeHexCell))
            .Select(h => CellToResource[h.SubTypeHexCell])
            .GroupBy(r => r)
            .ToDictionary(g => g.Key, g => g.Count());

        var needed = required
            .GroupBy(r => r)
            .ToDictionary(g => g.Key, g => g.Count());

        foreach (var (res, count) in needed)
        {
            if (available.GetValueOrDefault(res, 0) < count)
                return false;
        }

        return true;
    }

    private static List<HexTail> GetNeighbors(List<HexTail> cells, int column, int row)
    {
        var isLower = (column % 2 == 0) == true;
        var sideRow = isLower ? row + 1 : row - 1;
        var result = new List<HexTail>();

        foreach (var other in cells)
        {
            var columnDiff = Math.Abs(column - other.Column);
            var isNeighbor =
                (columnDiff == 0 && Math.Abs(row - other.Row) == 1) ||
                (columnDiff == 1 && (other.Row == row || other.Row == sideRow));

            if (isNeighbor)
                result.Add(other);
        }

        return result;
    }
}