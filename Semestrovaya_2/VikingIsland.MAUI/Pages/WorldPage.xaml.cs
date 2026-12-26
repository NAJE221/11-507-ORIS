using VikingIsland.Core.Abstractions;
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
using VikingIsland.Core.Models;
using VikingIsland.Core.Models.Player;
using VikingIsland.MAUI.Mappers;
using VikingIsland.MAUI.Rendering;
using VikingIsland.MAUI.Services;

namespace VikingIsland.MAUI.Pages;

public partial class WorldPage : ContentPage
{
    private const double W = 132 * 1180.0 / 1240;
    private const double H = 116 * 880.0 / 1010;

    private readonly GameSession _currentSession;
    private readonly TcpChatClient _client;

    private readonly MapRenderer _mapRenderer;
    private readonly PlayersProfilesRenderer _profilesRenderer;
    private FjordRenderer? _fjordRenderer;

    private readonly PlayerObject? _currentPlayer;

    private bool _isFjordInitialized;

    private readonly Queue<ResourceType> _resourcesToPlace = new();
    private readonly Queue<SubTypeHexCell> _drakkarsToPlace = new();

    private ResourceType? _currentResourceToPlace;
    private SubTypeHexCell? _currentDrakkarToPlace;

    public WorldPage(GameSession session, TcpChatClient client)
    {
        InitializeComponent();
        
#if WINDOWS
        MapScroll.HandlerChanged += (_, _) =>
        {
            if (MapScroll.Handler?.PlatformView is not Microsoft.UI.Xaml.Controls.ScrollViewer viewer)
                return;

            viewer.AddHandler(
                Microsoft.UI.Xaml.UIElement.PointerWheelChangedEvent,
                new Microsoft.UI.Xaml.Input.PointerEventHandler((_, e) =>
                {
                    var delta = e.GetCurrentPoint(viewer).Properties.MouseWheelDelta;
                    viewer.ChangeView(viewer.HorizontalOffset - delta, null, null);
                    e.Handled = true;
                }),
                handledEventsToo: true);
        };
#endif
        

        _currentSession = session;
        _client = client;

        _mapRenderer = new MapRenderer(Map, session, W, H);
        _profilesRenderer = new PlayersProfilesRenderer(PlayersProfiles);

        _mapRenderer.RenderMap();

        _currentPlayer = _currentSession.Players
            .FirstOrDefault(p => p.Id == client.PlayerId);

        if (_currentPlayer is not null)
        {
            _fjordRenderer = new FjordRenderer(
                FjordMap,
                _currentPlayer.FjordBoard,
                W,
                H);

            _fjordRenderer.Render();
            _isFjordInitialized = true;
        }

        _profilesRenderer.RenderProfiles(_currentSession.Players);

        _client.TileTakenReceived += OnTileTaken;
        _client.DrakkarTakenReceived += OnDrakkarTaken;
        _client.AxeTakenReceived += OnAxeTaken;
        _client.ActionRejectedReceived += OnActionRejected;
        _client.TurnChangedReceived += OnTurnChanged;
        _client.ShieldChangedReceived += OnShieldChanged;
        _client.GameFinishedReceived += OnGameFinished;
        
        UpdateShieldsBar();
        UpdateTurnBanner(_currentSession.GetCurrentPlayer());
    }

    private void OpenFjord()
    {
        if (_currentPlayer is null)
            return;

        if (!_isFjordInitialized || _fjordRenderer is null)
        {
            _fjordRenderer = new FjordRenderer(
                FjordMap,
                _currentPlayer.FjordBoard,
                W,
                H);

            _fjordRenderer.Render();
            _isFjordInitialized = true;
        }

        FjordMap.IsVisible = true;
        FjordOverlay.IsVisible = true;
    }

    private static SubTypeHexCell GetFjordTileType(ResourceType resource)
    {
        return resource switch
        {
            ResourceType.Forest => SubTypeHexCell.ForestOne,
            ResourceType.Sheep => SubTypeHexCell.SheepOne,
            ResourceType.Golden => SubTypeHexCell.GoldenOne,
            ResourceType.Home => SubTypeHexCell.HomeColor,
            ResourceType.Tower => SubTypeHexCell.TowerColor,
            ResourceType.Castle => SubTypeHexCell.CastleColor,
            ResourceType.Axe => SubTypeHexCell.KnightOne,
            ResourceType.Drakkar => SubTypeHexCell.DrakkarForest,
            _ => throw new ArgumentOutOfRangeException(nameof(resource))
        };
    }

    private static string GetResourceName(ResourceType resource)
    {
        return resource switch
        {
            ResourceType.Forest => "Дерево",
            ResourceType.Sheep => "Овцы",
            ResourceType.Golden => "Золото",
            ResourceType.Home => "Дом",
            ResourceType.Tower => "Башня",
            ResourceType.Castle => "Замок",
            ResourceType.Axe => "Топор",
            ResourceType.Drakkar => "Драккар",
            _ => resource.ToString()
        };
    }

    private void BeginResourcePlacement(List<ResourceType> rewards)
    {
        foreach (var resource in rewards)
        {
            if (resource is ResourceType.Forest
                or ResourceType.Sheep
                or ResourceType.Golden
                or ResourceType.Home
                or ResourceType.Tower
                or ResourceType.Castle
                or ResourceType.Axe)
            {
                _resourcesToPlace.Enqueue(resource);
            }
        }

        if (_resourcesToPlace.Count == 0 && _currentResourceToPlace is null && _currentDrakkarToPlace is null)
            return;

        OpenFjord();

        if (_currentResourceToPlace is null && _currentDrakkarToPlace is null)
            ShowNextResource();
    }

    private void ShowNextResource()
    {
        _currentResourceToPlace = null;
        _currentDrakkarToPlace = null;

        if (_resourcesToPlace.Count > 0)
        {
            _currentResourceToPlace = _resourcesToPlace.Dequeue();
            FjordPrompt.Text = $"Поставьте ресурс: {GetResourceName(_currentResourceToPlace.Value)}";
            FjordPrompt.IsVisible = true;
            FjordMap.IsVisible = true;
            return;
        }

        if (_drakkarsToPlace.Count > 0)
        {
            _currentDrakkarToPlace = _drakkarsToPlace.Dequeue();
            FjordPrompt.Text = "Поставьте драккар на фьорд";
            FjordPrompt.IsVisible = true;
            FjordMap.IsVisible = true;
            return;
        }

        FjordPrompt.IsVisible = false;
        FjordMap.IsVisible = false;
        FjordOverlay.IsVisible = false;
    }

    private void Map_Tapped(object? sender, TappedEventArgs e)
    {
        if (e.GetPosition(Map) is not Point p)
            return;

        HexTail? clicked = null;

        foreach (var hex in _mapRenderer.RenderedHexes)
        {
            var dx = Math.Abs(p.X - hex.Center.X) / (W / 2);
            var dy = Math.Abs(p.Y - hex.Center.Y) / (H / 2);

            if (dy <= 1 && dx + dy / 2 <= 1)
            {
                clicked = hex.Cell;
                break;
            }
        }

        if (clicked is not null)
        {
            _ = _client.TakeTileAsync(
                clicked.Column,
                clicked.Row);
        }
    }
    private void OnGameFinished(GameFinishedDto dto)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            var lines = dto.Scores.Select((s, i) =>
                $"{i + 1}. {s.PlayerName}: {s.TotalScore}");

            await DisplayAlertAsync("Итоги игры", string.Join("\n", lines), "В меню");
            
            _client.Dispose();
            await Navigation.PopToRootAsync();
        });
    }
    
    private void OnTileTaken(TakeTileDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            foreach (var change in dto.Changes)
            {
                var hex = FindHex(change.Column, change.Row);

                if (hex is null)
                    continue;

                hex.SubTypeHexCell = change.NewType;
                hex.Remaining = change.Remaining;

                hex.Occupants.Clear();
                hex.Occupants.UnionWith(
                    change.Heroes.Select(h => h.PlayerId));
            }

            _mapRenderer.RenderMap();

            ApplyRewards(dto.PlayerId, dto.Rewards);

            var player = _currentSession.Players
                .FirstOrDefault(p => p.Id == dto.PlayerId);

            if (player is not null)
                player.RemainingHeroes = dto.RemainingHeroes;

            if (dto.PlayerId == _client.PlayerId)
            {
                _currentSession.HeroMovedThisTurn = true;

                if (dto.Rewards.Count > 0)
                    BeginResourcePlacement(dto.Rewards);
            }

            _profilesRenderer.RenderProfiles(
                _currentSession.Players);
        });
    }

    private void ApplyRewards(
        string playerId,
        List<ResourceType> rewards)
    {
        var player = _currentSession.Players
            .FirstOrDefault(p => p.Id == playerId);

        if (player is null)
            return;

        foreach (var reward in rewards)
            player.Inventory.AddResources(reward);
    }

    private void OnDrakkarTaken(TakeDrakkarDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var change = dto.DrakkarChangedDto;

            if (change is null)
                return;

            var hex = FindHex(change.Column, change.Row);

            if (hex is null)
                return;

            hex.SubTypeHexCell = change.NewType;
            hex.Remaining = change.Remaining;

            _mapRenderer.UpdateHex(
                hex.Column,
                hex.Row,
                hex.SubTypeHexCell);

            ApplyRewards(
                dto.PlayerId,
                [ResourceType.Drakkar]);

            _profilesRenderer.RenderProfiles(
                _currentSession.Players);

            if (dto.PlayerId == _client.PlayerId &&
                dto.TakenDrakkarType is { } shipType)
            {
                _drakkarsToPlace.Enqueue(shipType);
                OpenFjord();

                if (_currentResourceToPlace is null && _currentDrakkarToPlace is null)
                    ShowNextResource();
            }
        });
    }

    private void OnActionRejected(TakeActionResponseDto dto)
    {
        string message;

        if (dto.TileResponse is not null)
        {
            message = GetTileErrorMessage(
                dto.TileResponse.Result);
        }
        else if (dto.DrakkarResponse is not null)
        {
            message = GetDrakkarErrorMessage(
                dto.DrakkarResponse.Result);
        }
        else if (dto.AxeResponse is not null)
        {
            message = GetTileErrorMessage(
                dto.AxeResponse.Result);
        }
        else
        {
            message = "Не удалось выполнить действие.";
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await DisplayAlertAsync(
                "Ошибка",
                message,
                "ОК");
        });
    }

    private void OnAxeTaken(TakeAxeDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var change = dto.AxeChangedDto;

            if (change is null)
                return;

            var axe = FindHex(change.Column, change.Row);

            if (axe is null)
                return;

            axe.SubTypeHexCell = change.NewType;

            var player = _currentSession.Players
                .FirstOrDefault(p => p.Id == dto.PlayerId);

            if (player is not null)
            {
                player.Score += dto.Score;

                var fjordAxeSlot = player.FjordBoard.Hexes
                    .FirstOrDefault(h => h.SubTypeHexCell == SubTypeHexCell.AxeDefault);

                if (fjordAxeSlot is not null)
                {
                    fjordAxeSlot.ChangeType(dto.TakenAxeType!.Value);
                    fjordAxeSlot.Remaining = 1;
                }
            }

            _mapRenderer.UpdateHex(
                axe.Column,
                axe.Row,
                axe.SubTypeHexCell);

            if (dto.PlayerId == _client.PlayerId &&
                _fjordRenderer is not null &&
                player is not null)
            {
                _fjordRenderer.Render();
            }

            _profilesRenderer.RenderProfiles(_currentSession.Players);
        });
    }

    private HexTail? FindHex(int column, int row)
    {
        return _currentSession.Hexes.FirstOrDefault(
            h => h.Column == column && h.Row == row);
    }

    private static string GetTileErrorMessage(TakeResult result)
    {
        return result switch
        {
            TakeResult.GameNotStarted =>
                "Игра ещё не началась.",

            TakeResult.InvalidRequest =>
                "Некорректный запрос.",

            TakeResult.NotAvailable =>
                "Этот тайл больше недоступен.",

            TakeResult.Occupied =>
                "Этот тайл уже занят.",

            TakeResult.NotYourTurn =>
                "Сейчас не ваш ход.",

            TakeResult.AlreadyPickedAxe =>
                "Вы уже забрали топор в этой игре.",

            TakeResult.NotEnoughAxes =>
                "У вас недостаточно топоров в инвентаре.",

            TakeResult.NoHeroesLeft =>
                "У вас закончились фигурки героев (лимит — 13).",

            _ =>
                "Не удалось выполнить действие."
        };
    }

    private static string GetDrakkarErrorMessage(
        DrakkarTakeResult result)
    {
        return result switch
        {
            DrakkarTakeResult.AlreadyTakenThisTurn =>
                "В этом ходу драккар уже был взят.",

            DrakkarTakeResult.NoDrakkarsAvailable =>
                "В колоде больше нет драккаров.",

            _ =>
                "Не удалось взять драккар."
        };
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _client.TileTakenReceived -= OnTileTaken;
        _client.DrakkarTakenReceived -= OnDrakkarTaken;
        _client.ActionRejectedReceived -= OnActionRejected;
        _client.AxeTakenReceived -= OnAxeTaken;
        _client.TurnChangedReceived -= OnTurnChanged;
        _client.ShieldChangedReceived -= OnShieldChanged;
    }

    private void FjordMap_Tapped(
        object? sender,
        TappedEventArgs e)
    {
        if (_currentPlayer is null || _fjordRenderer is null)
            return;

        if (e.GetPosition(FjordMap) is not Point p)
            return;

        HexTail? clicked = null;

        foreach (var hex in _fjordRenderer.RenderedHexes)
        {
            var dx = Math.Abs(p.X - hex.Center.X) / (W / 2);
            var dy = Math.Abs(p.Y - hex.Center.Y) / (H / 2);

            if (dy <= 1 && dx + dy / 2 <= 1)
            {
                clicked = hex.Cell;
                break;
            }
        }

        if (clicked is null)
            return;

        if (clicked.SubTypeHexCell != SubTypeHexCell.TileEmpty)
            return;

        SubTypeHexCell newType;

        if (_currentDrakkarToPlace is { } drakkarType)
        {
            newType = drakkarType;
        }
        else if (_currentResourceToPlace is { } resource)
        {
            newType = GetFjordTileType(resource);
        }
        else
        {
            return;
        }

        clicked.ChangeType(newType);
        clicked.Remaining = 1;

        _fjordRenderer.Render();

        ShowNextResource();
    }

    private async void EndTurn_Clicked(object? sender, EventArgs e)
    {
        if (!_currentSession.HeroMovedThisTurn)
        {
            await DisplayAlertAsync("Ошибка", "Сначала сделайте ход.", "ОК");
            return;
        }
        
        await _client.EndTurnAsync();
    }

    private void OnTurnChanged(TurnChangedDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var player = _currentSession.Players.FirstOrDefault(p => p.Id == dto.CurrentPlayerId);
            var color = player?.Color ?? dto.CurrentColor;

            var node = _currentSession.QueuePlayerColor.Find(color);
            if (node is not null)
                _currentSession.CurrentPlayerColor = node;

            _currentSession.HeroMovedThisTurn = false;
            _currentSession.ExtraHeroPlacedThisTurn = false;
            _currentSession.DrakkarTakenThisTurn = false;
            UpdateShieldsBar();
            
            UpdateTurnBanner(player);
            _profilesRenderer.RenderProfiles(_currentSession.Players);
        });
    }
    
    private async void OnDoubleVikingShield_Clicked(object? sender, EventArgs e)
        => await _client.ActivateShieldAsync(ShieldType.DoubleViking);

    private async void OnOccupiedCellShield_Clicked(object? sender, EventArgs e)
        => await _client.ActivateShieldAsync(ShieldType.OccupiedCell);

    private async void OnDoubleResourceShield_Clicked(object? sender, EventArgs e)
        => await _client.ActivateShieldAsync(ShieldType.DoubleResource);

    private void OnShieldChanged(ShieldChangedDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var player = _currentSession.Players.FirstOrDefault(p => p.Id == dto.PlayerId);
            if (player is null)
                return;

            player.Shields.Clear();
            foreach (var (type, enabled) in dto.Shields)
                player.Shields[type] = enabled;

            if (player.Id == _client.PlayerId)
                UpdateShieldsBar();
        });
    }
    
    private void UpdateShieldsBar()
    {
        if (_currentPlayer is null)
            return;

        ApplyShieldButtonState(ShieldDoubleVikingButton, ShieldType.DoubleViking);
        ApplyShieldButtonState(ShieldOccupiedCellButton, ShieldType.OccupiedCell);
        ApplyShieldButtonState(ShieldDoubleResourceButton, ShieldType.DoubleResource);
    }
    
    private void ApplyShieldButtonState(ImageButton button, ShieldType type)
    {
        var exists = _currentPlayer!.Shields.TryGetValue(type, out var isEnabled);

        if (!exists)
        {
            button.Source = HexCellImageMapping.Map(ShieldType.Closed);
            button.IsEnabled = true; 
            button.Opacity = 0.45;
            button.Scale = 1.0;
            return;
        }

        button.Source = HexCellImageMapping.Map(isEnabled ? ShieldType.Closed : type);
        button.IsEnabled = true;
        button.Opacity = isEnabled ? 0.85 : 1.0;
        button.Scale = isEnabled ? 1.06 : 1.0;
    }
    
    private void UpdateTurnBanner(PlayerObject? currentPlayer)
    {
        if (currentPlayer is null)
        {
            TurnLabel.Text = "Ожидание хода...";
            EndTurnButton.IsEnabled = false;
            return;
        }

        var isMyTurn = currentPlayer.Id == _client.PlayerId;
        TurnLabel.Text = isMyTurn
            ? $"Ваш ход"
            : $"Ходит: {currentPlayer.Name}";

        EndTurnButton.IsEnabled = isMyTurn;
    }
}