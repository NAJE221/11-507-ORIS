using System.Collections.Concurrent;
using VikingIsland.Server.Objects;

namespace VikingIsland.Server.Hubs;

internal class ConnectionHub
{
    private readonly ConcurrentDictionary<string, ClientObject> _clientObjects = [];

    internal void Add(ClientObject client)
    {
        _clientObjects.TryAdd(client.Id, client);
    }

    protected internal void RemoveConnection(string id)
    {
        if (_clientObjects.TryRemove(id, out var client))
            client.Close();
    }

    internal void CloseAll()
    {
        foreach (var client in _clientObjects)
            client.Value.Close();
    }

    internal async Task BroadcastMessageAssAsync(string message)
    {
        foreach (var client in _clientObjects)
        {
            await SendMessageAsync(client.Value, message);
        }
    }

    internal async Task SendToClientAsync(string message, string id)
    {
        if (_clientObjects.TryGetValue(id, out var client))
            await SendMessageAsync(client, message);
    }

    private async Task SendMessageAsync(ClientObject client, string message)
    {
        await client.Writer.WriteLineAsync(message);
        await client.Writer.FlushAsync();
    }
}