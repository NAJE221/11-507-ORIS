using VikingIsland.Core.Abstractions;
using VikingIsland.Core.DTOs.Player;
using VikingIsland.Core.Enums.Drakkar;
using VikingIsland.Core.Enums.Fjord;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.Player;
using VikingIsland.Core.Enums.Shield;
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Fjord;
using VikingIsland.Core.Models.Player;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Data;

// Все координаты в методах Add* задаются с 1, в модели они хранятся с 0.
public class DataSeeder
{
    private static readonly Drakkar[] DrakkarTemplates =
    [
        new(SubTypeHexCell.DrakkarForest, DrakkarBonus.Forest, 6),

        new(SubTypeHexCell.DrakkarSheep, DrakkarBonus.Sheep, 6),

        new(SubTypeHexCell.DrakkarGolden, DrakkarBonus.Gold, 4),

        new(SubTypeHexCell.DrakkarHome, DrakkarBonus.Home, 5),

        new(SubTypeHexCell.DrakkarTower, DrakkarBonus.Tower, 5),

        new(SubTypeHexCell.DrakkarCastle, DrakkarBonus.Castle, 4)
    ];

    public GameSession CreateGameSession(IReadOnlyList<PlayerDto> playerDtos)
    {
        return playerDtos.Count switch
        {
            1 or 2 => CreateGameSessionForTwoPlayers(playerDtos),
            3 => CreateGameSessionForThreePlayers(playerDtos),
            4 => CreateGameSessionForFourPlayers(playerDtos),
            _ => throw new ArgumentOutOfRangeException(nameof(playerDtos))
        };
    }

    private static GameSession CreateGameSessionForTwoPlayers(
        IReadOnlyList<PlayerDto> playerDtos)
    {
        var map = CreateMapForTwoPlayers();

        var dataForSession = GenerateDataForSession(playerDtos);

        return new GameSession(map,
            dataForSession.drakkars,
            dataForSession.players,
            dataForSession.colorQueue);
    }

    private static GameSession CreateGameSessionForThreePlayers(
        IReadOnlyList<PlayerDto> playerDtos)
    {
        var map = CreateMapForThreePlayers();

        var dataForSession = GenerateDataForSession(playerDtos);

        return new GameSession(map,
            dataForSession.drakkars,
            dataForSession.players,
            dataForSession.colorQueue);
    }

    private static GameSession CreateGameSessionForFourPlayers(
        IReadOnlyList<PlayerDto> playerDtos)
    {
        var map = CreateMapForFourPlayers();

        var dataForSession = GenerateDataForSession(playerDtos);

        return new GameSession(map,
            dataForSession.drakkars,
            dataForSession.players,
            dataForSession.colorQueue);
    }

    private static (Stack<Drakkar> drakkars,
        PlayerObject[] players,
        LinkedList<ColorPlayer> colorQueue) GenerateDataForSession(IReadOnlyList<PlayerDto> playerDtos)
    {
        var drakkarDeck = CreateDrakkarDeck();
        var players = CreatePlayers(playerDtos);
        var colorQueue = new LinkedList<ColorPlayer>(players.Select(p => p.Color));

        return (drakkarDeck, players, colorQueue);
    }

    private static List<HexTail> CreateMapForTwoPlayers()
    {
        List<HexTail> cells = [];

        AddDrakkar(cells, DrakkarBonus.Castle, 4, 1);
        AddDrakkar(cells, DrakkarBonus.Home, 5, 1);
        AddDrakkar(cells, DrakkarBonus.Sheep, 6, 1);
        AddDrakkar(cells, DrakkarBonus.Forest, 7, 1);
        AddDrakkar(cells, DrakkarBonus.Gold, 8, 1);

        AddAxe(cells, SubTypeHexCell.Axe3Score, 3, 2, 3, 7);
        AddAxe(cells, SubTypeHexCell.Axe6Score, 6, 3, 4, 7);
        AddAxe(cells, SubTypeHexCell.Axe10Score, 10, 4, 5, 7);
        AddAxe(cells, SubTypeHexCell.Axe15Score, 15, 5, 6, 7);
        AddAxe(cells, SubTypeHexCell.Axe21Score, 21, 6, 7, 7);

        AddHex(cells, SubTypeHexCell.ForestMore, 2, 5);
        AddHex(cells, SubTypeHexCell.GoldenMore, 2, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 3, 4);
        AddHex(cells, SubTypeHexCell.HomeColor, 3, 5);
        AddHex(cells, SubTypeHexCell.KnightMore, 3, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 4, 2);
        AddHex(cells, SubTypeHexCell.ForestMore, 4, 3);
        AddHex(cells, SubTypeHexCell.CastleColor, 4, 4);
        AddHex(cells, SubTypeHexCell.KnightMore, 4, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 4, 6);

        AddHex(cells, SubTypeHexCell.ForestMore, 5, 2);
        AddHex(cells, SubTypeHexCell.TowerColor, 5, 3);
        AddHex(cells, SubTypeHexCell.KnightMore, 5, 4);
        AddHex(cells, SubTypeHexCell.ForestMore, 5, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 5, 6);

        AddHex(cells, SubTypeHexCell.GoldenMore, 6, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 6, 3);
        AddHex(cells, SubTypeHexCell.KnightMore, 6, 4);
        AddHex(cells, SubTypeHexCell.TowerColor, 6, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 6, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 7, 2);
        AddHex(cells, SubTypeHexCell.ForestMore, 7, 3);
        AddHex(cells, SubTypeHexCell.SheepMore, 7, 4);
        AddHex(cells, SubTypeHexCell.GoldenMore, 7, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 7, 6);

        AddHex(cells, SubTypeHexCell.ForestMore, 8, 2);
        AddHex(cells, SubTypeHexCell.HomeColor, 8, 3);
        AddHex(cells, SubTypeHexCell.ForestMore, 8, 4);
        AddHex(cells, SubTypeHexCell.HomeColor, 8, 5);
        AddHex(cells, SubTypeHexCell.KnightMore, 8, 6);

        AddHex(cells, SubTypeHexCell.KnightMore, 9, 2);
        AddHex(cells, SubTypeHexCell.CastleColor, 9, 3);
        AddHex(cells, SubTypeHexCell.KnightMore, 9, 4);
        AddHex(cells, SubTypeHexCell.GoldenMore, 9, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 9, 6);

        AddHex(cells, SubTypeHexCell.KnightMore, 10, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 10, 3);
        AddHex(cells, SubTypeHexCell.ForestMore, 10, 4);
        AddHex(cells, SubTypeHexCell.TowerColor, 10, 5);
        AddHex(cells, SubTypeHexCell.GoldenMore, 10, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 11, 2);
        AddHex(cells, SubTypeHexCell.TowerColor, 11, 3);
        AddHex(cells, SubTypeHexCell.GoldenMore, 11, 4);
        AddHex(cells, SubTypeHexCell.KnightMore, 11, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 11, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 12, 2);
        AddHex(cells, SubTypeHexCell.HomeColor, 12, 3);
        AddHex(cells, SubTypeHexCell.SheepMore, 12, 4);

        AddHex(cells, SubTypeHexCell.ForestMore, 13, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 13, 3);

        ConnectNeighbors(cells, evenColumnsLower: false);

        return cells;
    }

    private static List<HexTail> CreateMapForThreePlayers()
    {
        List<HexTail> cells = CreateMapForTwoPlayers();

        AddHex(cells, SubTypeHexCell.KnightMore, 12, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 12, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 13, 4);
        AddHex(cells, SubTypeHexCell.HomeColor, 13, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 13, 6);

        AddHex(cells, SubTypeHexCell.ForestMore, 14, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 14, 3);
        AddHex(cells, SubTypeHexCell.GoldenMore, 14, 4);
        AddHex(cells, SubTypeHexCell.TowerColor, 14, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 14, 6);

        AddHex(cells, SubTypeHexCell.GoldenMore, 15, 2);
        AddHex(cells, SubTypeHexCell.TowerColor, 15, 3);
        AddHex(cells, SubTypeHexCell.ForestMore, 15, 4);
        AddHex(cells, SubTypeHexCell.KnightMore, 15, 5);
        AddHex(cells, SubTypeHexCell.KnightMore, 15, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 16, 2);
        AddHex(cells, SubTypeHexCell.GoldenMore, 16, 3);
        AddHex(cells, SubTypeHexCell.KnightMore, 16, 4);
        AddHex(cells, SubTypeHexCell.CastleColor, 16, 5);
        AddHex(cells, SubTypeHexCell.KnightMore, 16, 6);

        AddHex(cells, SubTypeHexCell.ForestMore, 17, 4);
        AddHex(cells, SubTypeHexCell.HomeColor, 17, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 17, 6);

        AddHex(cells, SubTypeHexCell.ForestMore, 18, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 18, 6);

        foreach (var hex in cells)
            hex.Neighbors.Clear();

        ConnectNeighbors(cells, evenColumnsLower: false);

        return cells;
    }

    private static List<HexTail> CreateMapForFourPlayers()
    {
        List<HexTail> cells = CreateMapForThreePlayers();

        AddHex(cells, SubTypeHexCell.SheepMore, 17, 2);
        AddHex(cells, SubTypeHexCell.ForestMore, 17, 3);

        AddHex(cells, SubTypeHexCell.ForestMore, 18, 2);
        AddHex(cells, SubTypeHexCell.HomeColor, 18, 3);
        AddHex(cells, SubTypeHexCell.ForestMore, 18, 4);

        AddHex(cells, SubTypeHexCell.KnightMore, 19, 2);
        AddHex(cells, SubTypeHexCell.CastleColor, 19, 3);
        AddHex(cells, SubTypeHexCell.KnightMore, 19, 4);
        AddHex(cells, SubTypeHexCell.GoldenMore, 19, 5);
        AddHex(cells, SubTypeHexCell.SheepMore, 19, 6);

        AddHex(cells, SubTypeHexCell.KnightMore, 20, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 20, 3);
        AddHex(cells, SubTypeHexCell.ForestMore, 20, 4);
        AddHex(cells, SubTypeHexCell.TowerColor, 20, 5);
        AddHex(cells, SubTypeHexCell.GoldenMore, 20, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 21, 2);
        AddHex(cells, SubTypeHexCell.TowerColor, 21, 3);
        AddHex(cells, SubTypeHexCell.GoldenMore, 21, 4);
        AddHex(cells, SubTypeHexCell.KnightMore, 21, 5);
        AddHex(cells, SubTypeHexCell.ForestMore, 21, 6);

        AddHex(cells, SubTypeHexCell.SheepMore, 22, 2);
        AddHex(cells, SubTypeHexCell.HomeColor, 22, 3);
        AddHex(cells, SubTypeHexCell.SheepMore, 22, 4);

        AddHex(cells, SubTypeHexCell.ForestMore, 23, 2);
        AddHex(cells, SubTypeHexCell.KnightMore, 23, 3);

        foreach (var hex in cells)
            hex.Neighbors.Clear();

        ConnectNeighbors(cells, evenColumnsLower: false);

        return cells;
    }

    private static FjordBoard CreateFjordBoard()
    {
        List<HexTail> cells = [];
        List<FjordBuilding> buildings = [];
        
        AddBuilding(buildings, FjordBuildingType.Altar, 2, 3);
        AddBuilding(buildings, FjordBuildingType.JarlCastle, 5, 5);
        AddBuilding(buildings, FjordBuildingType.Port, 6, 2);

        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 1); 
        AddHex(cells, SubTypeHexCell.TileEmpty, 2, 1); 
        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 1); 
        
        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 5);
        AddHex(cells, SubTypeHexCell.TileEmpty, 1, 6);

        AddHex(cells, SubTypeHexCell.AxeDefault, 2, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 2, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 2, 5);
        AddHex(cells, SubTypeHexCell.TileEmpty, 2, 6);
        AddHex(cells, SubTypeHexCell.TileEmpty, 2, 7);

        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 5);
        AddHex(cells, SubTypeHexCell.TileEmpty, 3, 6);

        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 1);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 5);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 6);
        AddHex(cells, SubTypeHexCell.TileEmpty, 4, 7);

        AddHex(cells, SubTypeHexCell.TileEmpty, 5, 1);
        AddHex(cells, SubTypeHexCell.TileEmpty, 5, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 5, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 5, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 5, 6);

        AddHex(cells, SubTypeHexCell.TileEmpty, 6, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 6, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 6, 5);
        AddHex(cells, SubTypeHexCell.TileEmpty, 6, 6);

        AddHex(cells, SubTypeHexCell.TileEmpty, 7, 2);
        AddHex(cells, SubTypeHexCell.TileEmpty, 7, 3);
        AddHex(cells, SubTypeHexCell.TileEmpty, 7, 4);
        AddHex(cells, SubTypeHexCell.TileEmpty, 7, 5);

        ConnectNeighbors(cells, evenColumnsLower: true);

        return new FjordBoard(cells, buildings);
    }

    private static Stack<Drakkar> CreateDrakkarDeck()
    {
        var cards = DrakkarTemplates
            .SelectMany(template => Enumerable
                .Range(0, template.Count)
                .Select(_ => CopyDrakkar(template)))
            .ToArray();

        Random.Shared.Shuffle(cards);

        return new Stack<Drakkar>(cards);
    }

    private static PlayerObject[] CreatePlayers(IReadOnlyList<PlayerDto> playerDtos)
    {
        var colors = Enum.GetValues<ColorPlayer>();

        return playerDtos
            .Select((dto, index) => new PlayerObject(
                dto.Name,
                colors[index],
                new PlayerInventory(),
                CreateFjordBoard(),
                dto.Id))
            .ToArray();
    }


    private static void AddHex(
        List<HexTail> cells,
        SubTypeHexCell type,
        int column,
        int row)
    {
        cells.Add(new HexCell(type, column - 1, row - 1, GetRemaining(type)));
    }

    private static void AddDrakkar(
        List<HexTail> cells,
        DrakkarBonus bonus,
        int column,
        int row)
    {
        var template = DrakkarTemplates.First(d => d.Bonus == bonus);

        cells.Add(CopyDrakkar(template, column - 1, row - 1));
    }

    private static Drakkar CopyDrakkar(Drakkar template, int column = 0, int row = 0)
    {
        return new Drakkar(
            template.SubTypeHexCell,
            template.Bonus,
            template.Count)
        {
            Column = column,
            Row = row
        };
    }

    private static void AddAxe(
        List<HexTail> cells,
        SubTypeHexCell type,
        int score,
        int requiredAxes,
        int column,
        int row)
    {
        cells.Add(new Axe(type, score, requiredAxes, column - 1, row - 1));
    }
    
    private static void AddBuilding(
        List<FjordBuilding> buildings,
        FjordBuildingType type,
        int column,
        int row)
    {
        buildings.Add(new FjordBuilding(type, column - 1, row - 1));
    }

    private static int GetRemaining(SubTypeHexCell type)
    {
        return type switch
        {
            SubTypeHexCell.HomeColor
                or SubTypeHexCell.TowerColor
                or SubTypeHexCell.CastleColor => 3,

            _ => 1
        };
    }

    private static void ConnectNeighbors(List<HexTail> cells, bool evenColumnsLower)
    {
        foreach (var hex in cells)
        {
            var isLower = (hex.Column % 2 == 0) == evenColumnsLower;
            var sideRow = isLower ? hex.Row + 1 : hex.Row - 1;

            foreach (var other in cells)
            {
                var columnDiff = Math.Abs(hex.Column - other.Column);

                var isNeighbor =
                    (columnDiff == 0 && Math.Abs(hex.Row - other.Row) == 1) ||
                    (columnDiff == 1 && (other.Row == hex.Row || other.Row == sideRow));

                if (isNeighbor)
                    hex.Neighbors.Add(other);
            }
        }
    }
}