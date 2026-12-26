using System.Net.Sockets;
using System.Text.Json;
using VikingIsland.Core.DTOs.Messages.Client;
using VikingIsland.Core.DTOs.Messages.Server;
using VikingIsland.Core.DTOs.Score;
using VikingIsland.Core.DTOs.Shield;
using VikingIsland.Core.DTOs.Take;
using VikingIsland.Core.DTOs.Take.TakeAxe;
using VikingIsland.Core.DTOs.Take.TakeDrakkar;
using VikingIsland.Core.DTOs.Take.TakeTile;
using VikingIsland.Core.DTOs.Turn;
using VikingIsland.Core.Enums.MessageTypes;
using VikingIsland.Core.Enums.Shield;
using VikingIsland.Core.Models;

namespace VikingIsland.MAUI.Services;

public class TcpChatClient : IDisposable
{
    private TcpClient? _tcpClient;
    private StreamReader? _streamReader;
    private StreamWriter? _streamWriter;

    public event Action<string?>? MessageReceived;
    public event Action<GameSession?>? GameStartedReceived;

    public event Action<TakeTileDto>? TileTakenReceived;
    public event Action<TakeDrakkarDto>? DrakkarTakenReceived;
    public event Action<TakeActionResponseDto>? ActionRejectedReceived;
    public event Action<TakeAxeDto>? AxeTakenReceived;
    public event Action<TurnChangedDto>? TurnChangedReceived;
    public event Action<ShieldChangedDto>? ShieldChangedReceived;
    public event Action<GameFinishedDto>? GameFinishedReceived;
    
    public event Action? Joined;
    public event Action<string>? JoinFailed;
    
    public string? PlayerId { get; private set; }

    public async Task ConnectAsync(
        string host,
        int port,
        string userName)
    {
        if (_tcpClient is not null)
            throw new InvalidOperationException("Клиент уже подключён.");

        if (string.IsNullOrWhiteSpace(userName))
            return;

        var client = new TcpClient();

        var request = new ClientRequestMessage(
            ClientMessageType.JoinLobby,
            userName);

        try
        {
            await client.ConnectAsync(host, port);

            GetStream(client);
            _tcpClient = client;

            var json = JsonSerializer.Serialize(request);

            await _streamWriter!.WriteLineAsync(json);

            _ = ReceiveMessageAsync();
        }
        catch
        {
            client.Dispose();

            _streamWriter?.Dispose();
            _streamReader?.Dispose();

            _streamWriter = null;
            _streamReader = null;
            _tcpClient = null;

            throw;
        }
    }

    public async Task SendMessageAsync(string message)
    {
        if (_streamWriter is null)
            throw new InvalidOperationException(
                "Нет подключения к серверу.");

        await _streamWriter.WriteLineAsync(message);
    }

    public Task TakeTileAsync(int column, int row)
    {
        var request = new ClientRequestMessage(
            ClientMessageType.TakeTile,
            new TakeTileRequest(column, row));

        return SendMessageAsync(JsonSerializer.Serialize(request));
    }

    private void GetStream(TcpClient tcpClient)
    {
        var stream = tcpClient.GetStream();

        _streamReader = new StreamReader(stream);

        _streamWriter = new StreamWriter(stream)
        {
            AutoFlush = true
        };
    }

    private async Task ReceiveMessageAsync()
    {
        try
        {
            while (_streamReader is not null)
            {
                var json = await _streamReader.ReadLineAsync();

                if (json is null)
                    break;

                HandleMessage(json);
            }
        }
        catch (IOException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ObjectDisposedException)
        {
           
        }
    }
    
    public Task ActivateShieldAsync(ShieldType shieldType)
    {
        var request = new ClientRequestMessage(ClientMessageType.ActivateShield, new ActivateShieldRequest(shieldType));
        return SendMessageAsync(JsonSerializer.Serialize(request));
    }

    private void HandleMessage(string json)
    {
        var response =
            JsonSerializer.Deserialize<ServerResponseMessage>(json);

        if (response is null)
            return;

        CheckTypeResponse(response);
    }

    private void CheckTypeResponse(ServerResponseMessage response)
    {
        if (response.Data is not JsonElement data)
            return;

        switch (response.Type)
        {
            case ServerMessageType.ChatMessage:
                MessageReceived?.Invoke(data.ToString());
                break;

            case ServerMessageType.PlayerJoined:
                MessageReceived?.Invoke(
                    $"{data} вошёл в лобби");
                break;
            
            case ServerMessageType.PlayerIdAssigned:
                PlayerId = data.GetString();
                Joined?.Invoke();
                break;

            case ServerMessageType.GameStarted:
            {
                var session = data.Deserialize<GameSession>();

                if (session is not null)
                    GameStartedReceived?.Invoke(session);

                break;
            }

            case ServerMessageType.TileTaken:
            {
                var dto = data.Deserialize<TakeTileDto>();

                if (dto is not null)
                    TileTakenReceived?.Invoke(dto);

                break;
            }

            case ServerMessageType.DrakkarTaken:
            {
                var dto = data.Deserialize<TakeDrakkarDto>();

                if (dto is not null)
                    DrakkarTakenReceived?.Invoke(dto);

                break;
            }
            
            case ServerMessageType.AxeTaken:
            {
                var dto = data.Deserialize<TakeAxeDto>();

                if (dto is not null)
                    AxeTakenReceived?.Invoke(dto);

                break;
            }
            
            case ServerMessageType.ShieldChanged:
                if (data.Deserialize<ShieldChangedDto>() is { } shieldDto)
                    ShieldChangedReceived?.Invoke(shieldDto);
                break;

            case ServerMessageType.ActionRejected:
            {
                if (data.ValueKind == JsonValueKind.Object)
                {
                    var dto = data.Deserialize<TakeActionResponseDto>();
                    if (dto is not null)
                        ActionRejectedReceived?.Invoke(dto);
                }
                else if (data.ValueKind == JsonValueKind.String)
                {
                    var text = data.GetString() ?? "Действие отклонено.";
                    if (PlayerId is null)
                        JoinFailed?.Invoke(text);
                    else
                        MessageReceived?.Invoke(text);
                }
                break;
            }
            
            case ServerMessageType.TurnChanged:
            {
                var dto = data.Deserialize<TurnChangedDto>();
                if (dto is not null)
                    TurnChangedReceived?.Invoke(dto);
                break;
            }
            
            case ServerMessageType.GameFinished:
                if (data.Deserialize<GameFinishedDto>() is { } finishedDto)
                    GameFinishedReceived?.Invoke(finishedDto);
                break;
            
        }
    }
    
    public Task EndTurnAsync()
    {
        var request = new ClientRequestMessage(
            ClientMessageType.EndTurn,
            null);

        return SendMessageAsync(JsonSerializer.Serialize(request));
    }
    
    public Task FinishGameAsync()
    {
        var request = new ClientRequestMessage(ClientMessageType.FinishGame, null);
        return SendMessageAsync(JsonSerializer.Serialize(request));
    }

    public void Dispose()
    {
        _streamReader?.Dispose();
        _streamWriter?.Dispose();
        _tcpClient?.Dispose();

        _streamReader = null;
        _streamWriter = null;
        _tcpClient = null;
    }
}