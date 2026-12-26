using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Data;
using VikingIsland.Core.DTOs.Player;
using VikingIsland.Core.DTOs.Score;
using VikingIsland.Core.DTOs.Shield;
using VikingIsland.Core.DTOs.Take;
using VikingIsland.Core.DTOs.Take.TakeAxe;
using VikingIsland.Core.DTOs.Take.TakeDrakkar;
using VikingIsland.Core.DTOs.Take.TakeTile;
using VikingIsland.Core.DTOs.Turn;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.Shield;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Mappers;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;
using VikingIsland.Core.Models.World;
using VikingIsland.Core.Services;

namespace VikingIsland.Server.Managers;

public class GameManager(
    TileTakeService tileTakeService,
    DrakkarTakeService drakkarTakeService,
    AxeTakeService axeTakeService,
    ScoreService scoreService)
{
    private readonly DataSeeder _dataSeeder = new();
    private readonly Lock _lock = new();

    private GameSession? CurrentSession { get; set; }
    private bool IsGameStarted => CurrentSession != null;
    

    private TileTakeService TileTakeService { get; } = tileTakeService;
    
    public GameSession StartGame(
        IReadOnlyList<PlayerDto> playersNames)
    {
        if (IsGameStarted)
            throw new InvalidOperationException(
                "Игра уже запущена");
        
        if(playersNames.Count is <= 0 or > 4)
            throw new ArgumentOutOfRangeException(
                nameof(playersNames), 
                "Количество игроков не соответвует норме!");
        
        CurrentSession = _dataSeeder.CreateGameSession(playersNames);
            
        return CurrentSession;
    }
    
    public (ShieldChangedDto? Dto, string? Error) ActivateShield(string playerId, ShieldType shieldType)
    {
        lock (_lock)
        {
            if (CurrentSession is null)
                return (null, "Игра ещё не началась.");

            var player = CurrentSession.Players.FirstOrDefault(p => p.Id == playerId);
            if (player is null || !CurrentSession.IsCurrentPlayer(player.Color))
                return (null, "Сейчас не ваш ход.");

            if (!player.Shields.TryGetValue(shieldType, out var isEnabled))
                return (null, "Этот щит недоступен.");

            if (isEnabled)
                return (null, "Этот щит уже применён/активирован.");

            player.Shields[shieldType] = true;

            return (CreateShieldDto(player), null);
        }
    }

    public TakeActionResponseDto TakeHandler(string playerId, int column, int row)
    {
        if (CurrentSession == null)
            return new TakeActionResponseDto(CreateErrorResponse(playerId, 
                TakeResult.GameNotStarted) , null, null);
        
        var player = CurrentSession.Players.FirstOrDefault(p => p.Id == playerId);

        if(player is null)
            return new TakeActionResponseDto(CreateErrorResponse(playerId, 
                TakeResult.InvalidRequest), null, null);
        
        var isCurrentPlayer = CurrentSession.IsCurrentPlayer(player.Color);
        
        if(!isCurrentPlayer)
            return new TakeActionResponseDto(CreateErrorResponse(playerId, 
                TakeResult.NotYourTurn),  null, null);
        
        var hex = CurrentSession.Hexes.FirstOrDefault(
            h => h.Column == column && h.Row == row);

        if (hex is null)
            return new TakeActionResponseDto(CreateErrorResponse(playerId, 
                TakeResult.InvalidRequest), null,  null);

        return hex.TypeHexCell switch
        {
            HexCellType.Tail =>
                new TakeActionResponseDto(
                    TakeTile(hex, player),
                    null,
                    null),

            HexCellType.Drakkar =>
                new TakeActionResponseDto(
                    null,
                    TakeDrakkar(hex, player),
                    null),

            HexCellType.Axe =>
                new TakeActionResponseDto(
                    null,
                    null,
                    TakeAxe(hex, player)),

            _ => new TakeActionResponseDto(
                CreateErrorResponse(
                    playerId,
                    TakeResult.InvalidRequest),
                null,
                null)
        };

    }

    public TakeTileDto TakeTile(HexTail hex, PlayerObject player)
    {
        lock (_lock)
        {
            var (result, turn) = TileTakeService.Take(CurrentSession, hex, player);
            
            var map = TurnMapper.ToDto(
                CurrentSession, player, result, turn);

            return map;
        }
    }

    public TakeDrakkarDto TakeDrakkar(HexTail hexTail, PlayerObject player)
    {
        lock (_lock)
        {
            var result = drakkarTakeService.Take(hexTail,CurrentSession!, player);
            
            if(result.drakkarTakeResult != DrakkarTakeResult.Success)
                return new TakeDrakkarDto(result.drakkarTakeResult, 
                    null, 
                    0,
                    null);
            
            var newDrakkar = result.newDrakkar;
            
            return new TakeDrakkarDto(
                DrakkarTakeResult.Success,
                player.Id,
                hexTail.SubTypeHexCell,
                new DrakkarChangedDto(
                    newDrakkar.Column,
                    newDrakkar.Row,
                    newDrakkar.SubTypeHexCell,
                    newDrakkar.Remaining
                    ));
        }
    }
    
    public TakeAxeDto TakeAxe(HexTail hex, PlayerObject player)
    {
        lock (_lock)
        {
            if (hex is not Axe axe)
            {
                return new TakeAxeDto(
                    TakeResult.InvalidRequest,
                    player.Id,
                    0,
                    0,
                    null);
            }

            var hexOldSubType = hex.SubTypeHexCell;
            var result = axeTakeService.Take(axe, player);

            if (result != TakeResult.Success)
            {
                return new TakeAxeDto(
                    result,
                    player.Id,
                    0,
                    0,
                    null);
            }

            return new TakeAxeDto(
                TakeResult.Success,
                player.Id,
                axe.Score,
                hexOldSubType,
                new AxeChangedDto(
                    axe.Column,
                    axe.Row,
                    axe.SubTypeHexCell));
        }
    }
    
    

    public EndTurnResult EndTurn(string playerId)
    {
        lock (_lock)
        {
            if (CurrentSession is null)
                return new EndTurnResult(null, null);

            var player = CurrentSession.Players.FirstOrDefault(p => p.Id == playerId);
            if (player is null || !CurrentSession.IsCurrentPlayer(player.Color))
                return new EndTurnResult(null, null);

            foreach (var item in player.Shields)
            {
                if (item.Value)
                    player.Shields.Remove(item.Key);
            }

            var isGameOver = CurrentSession.MoveNextPlayer();

            if (isGameOver)
            {
                var results = scoreService.CalculateResults(CurrentSession);
                CurrentSession = null;
                return new EndTurnResult(null, results);
            }

            var nextPlayer = CurrentSession.GetCurrentPlayer();
            if (nextPlayer is null)
                return new EndTurnResult(null, null);

            var turnDto = new TurnChangedDto(nextPlayer.Id, nextPlayer.Name, nextPlayer.Color);
            return new EndTurnResult(turnDto, null);
        }
    }

    public GameFinishedDto? FinishGame()
    {
        lock (_lock)
        {
            if (CurrentSession is null)
                return null;

            var results = scoreService.CalculateResults(CurrentSession);
            CurrentSession = null;
            return results;
        }
    }
    
    private static ShieldChangedDto CreateShieldDto(PlayerObject player)
        => new(player.Id, new Dictionary<ShieldType, bool>(player.Shields));
    
    private TakeTileDto CreateErrorResponse(
        string playerId,
        TakeResult result)
    {
        return new TakeTileDto(
            result,
            0,
            playerId,
            [], 
            []);
    }
    
    public record EndTurnResult(
        TurnChangedDto? TurnDto,
        GameFinishedDto? FinishedDto);
}