using System.Text.Json;
using VikingIsland.Core.DTOs.Messages.Client;
using VikingIsland.Core.DTOs.Messages.Server;
using VikingIsland.Core.DTOs.Player;
using VikingIsland.Core.DTOs.Shield;
using VikingIsland.Core.DTOs.Take;
using VikingIsland.Core.DTOs.Take.TakeTile;
using VikingIsland.Core.Enums.MessageTypes;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Extensions.Message;
using VikingIsland.Server.Hubs;
using VikingIsland.Server.Managers;
using VikingIsland.Server.Objects;

namespace VikingIsland.Server.Dispatchers;

internal class MessageDispatcher(
    ConnectionHub hub,
    LobbyManager lobby,
    GameManager game)
{
    internal async Task HandleMessageAsync(
        ClientObject client,
        string jsonRequest)
    {
        var request = JsonSerializer.Deserialize<ClientRequestMessage>(
            jsonRequest);

        if (request is null)
            return;

        switch (request.Type)
        {
            case ClientMessageType.JoinLobby:
                await OnJoinLobbyAsync(client, request);
                break;

            case ClientMessageType.ChatMessage:
                await OnChatMessageAsync(client, request);
                break;

            case ClientMessageType.StartGame:
                await OnStartGameAsync(client.Id);
                break;
            
            case ClientMessageType.EndTurn:
                await OnEndTurnAsync(client);
                break;

            case ClientMessageType.TakeTile:
                await OnTakeTileAsync(client, request);
                break;
            
            case ClientMessageType.FinishGame:
                await OnFinishGameAsync();
                break;
            
            case ClientMessageType.ActivateShield:
                await OnActivateShieldAsync(client, request);
                break;
        }
    }
    
    private async Task OnEndTurnAsync(ClientObject client)
    {
        var result = game.EndTurn(client.Id);

        if (result.TurnDto is null && result.FinishedDto is null)
        {
            await SendToClientAsync(
                ServerMessageType.ActionRejected,
                "Сейчас не ваш ход.",
                client.Id);
            return;
        }

        if (result.FinishedDto is not null)
        {
            await BroadcastAsync(ServerMessageType.GameFinished, result.FinishedDto);
            
            lobby.Clear();
            hub.CloseAll();
            return;
        }

        await BroadcastAsync(ServerMessageType.TurnChanged, result.TurnDto!);
    }
    
    private async Task OnFinishGameAsync()
    {
        var results = game.FinishGame();
        if (results is null)
            return;

        await BroadcastAsync(ServerMessageType.GameFinished, results);
    }
    
    private async Task OnActivateShieldAsync(ClientObject client, ClientRequestMessage request)
    {
        var data = request.Data?.GetData<ActivateShieldRequest>();
        if (data is null)
        {
            await SendToClientAsync(ServerMessageType.ActionRejected, 
                "Некорректный запрос щита.",
                client.Id);
            return;
        }

        var (dto, error) = game.ActivateShield(client.Id, data.ShieldType);
        if (dto is null)
        {
            await SendToClientAsync(
                ServerMessageType.ActionRejected, 
                error ?? "Щит недоступен.", client.Id);
            return;
        }

        await BroadcastAsync(ServerMessageType.ShieldChanged, dto);
    }
    

    private async Task OnJoinLobbyAsync(
        ClientObject client,
        ClientRequestMessage request)
    {
        var userName = request.Data?.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(userName))
            return;

        var playerDto = new PlayerDto(client.Id, userName);

        if (!lobby.TryAddPlayer(playerDto))
        {
            await SendToClientAsync(
                ServerMessageType.ActionRejected,
                "Этот никнейм занят",
                client.Id);
            return;
        }

        client.PlayerName = userName;

        await SendChatMessage(
            $"<b>{userName}</b>",
            ServerMessageType.PlayerJoined);
        
        await SendToClientAsync(
            ServerMessageType.PlayerIdAssigned,
            client.Id,
            client.Id);
    }

    private async Task OnChatMessageAsync(
        ClientObject client,
        ClientRequestMessage request)
    {
        var message = $"<b>{client.PlayerName}:</b> {request.Data}";

        await SendChatMessage(
            message,
            ServerMessageType.ChatMessage);
    }

    private async Task OnStartGameAsync(string playerId)
    {
        if (!lobby.CanStart())
        {
            await SendToClientAsync(
                ServerMessageType.ActionRejected,
                "Некорректное количество игроков",
                playerId);

            return;
        }

        var session = game.StartGame(lobby.GetPlayersNames());

        await BroadcastAsync(
            ServerMessageType.GameStarted,
            session);
    }

    private async Task OnTakeTileAsync(
        ClientObject client,
        ClientRequestMessage request)
    {
        var data = request.Data?.GetData<TakeTileRequest>();

        if (data is null)
        {
            var error = new TakeActionResponseDto(
                new TakeTileDto(
                    TakeResult.InvalidRequest,
                    0,
                    client.Id,
                    [],
                    []),
                null,
                null);

            await SendToClientAsync(
                ServerMessageType.ActionRejected,
                error,
                client.Id);

            return;
        }

        var result = game.TakeHandler(
            client.Id,
            data.Column,
            data.Row);
        
        
        if (result.TileResponse is not null)
        {
            if (result.TileResponse.Result != TakeResult.Success)
            {
                await SendToClientAsync(
                    ServerMessageType.ActionRejected,
                    result,
                    client.Id);

                return;
            }

            await BroadcastAsync(
                ServerMessageType.TileTaken,
                result.TileResponse);

            return;
        }

        if (result.DrakkarResponse is not null)
        {
            if (result.DrakkarResponse.Result != DrakkarTakeResult.Success)
            {
                await SendToClientAsync(
                    ServerMessageType.ActionRejected,
                    result,
                    client.Id);

                return;
            }

            await BroadcastAsync(
                ServerMessageType.DrakkarTaken,
                result.DrakkarResponse);

            return;
        }
        
        if (result.AxeResponse is not null)
        {
            if (result.AxeResponse.Result != TakeResult.Success)
            {
                await SendToClientAsync(
                    ServerMessageType.ActionRejected,
                    result,
                    client.Id);

                return;
            }

            await BroadcastAsync(
                ServerMessageType.AxeTaken,
                result.AxeResponse);

            return;
        }

        await SendToClientAsync(
            ServerMessageType.ActionRejected,
            "Не удалось выполнить действие",
            client.Id);
    }

    private async Task SendChatMessage(
        string? message,
        ServerMessageType type)
    {
        if (message is null)
            return;

        await BroadcastAsync(type, message);
    }

    private async Task BroadcastAsync(
        ServerMessageType type,
        object data)
    {
        var response = new ServerResponseMessage(type, data);

        var json = JsonSerializer.Serialize(response);

        await hub.BroadcastMessageAssAsync(json);
    }

    private async Task SendToClientAsync(
        ServerMessageType type,
        object data,
        string clientId)
    {
        var response = new ServerResponseMessage(type, data);

        var json = JsonSerializer.Serialize(response);

        await hub.SendToClientAsync(json, clientId);
    }
}