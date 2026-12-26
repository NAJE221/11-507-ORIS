namespace VikingIsland.Core.DTOs.Score;

public record PlayerScoreDto(
    string PlayerId,
    string PlayerName,
    int AxeScore,
    int ResourceScore,
    int DrakkarBonusScore,
    int DrakkarPenaltyScore,
    int BuildingScore,
    int TotalScore);

public record GameFinishedDto(List<PlayerScoreDto> Scores);