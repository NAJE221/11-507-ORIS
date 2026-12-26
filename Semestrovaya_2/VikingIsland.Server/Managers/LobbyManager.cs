using VikingIsland.Core.DTOs;
using VikingIsland.Core.DTOs.Player;

namespace VikingIsland.Server.Managers;

public class LobbyManager
{
    private readonly List<PlayerDto> _playersNames = [];

    public bool TryAddPlayer(PlayerDto playerDto)
    {
        var name = playerDto.Name.Trim();

        foreach (var playerName in _playersNames)
        {
            if(playerName.Name == name)
                return false;
        }
        
        _playersNames.Add(new PlayerDto(playerDto.Id, name));
        return true;
    }

    public bool CanStart()
    {
        return _playersNames.Count is >= 1 and <= 4;
    }

    public IReadOnlyList<PlayerDto> GetPlayersNames()
    {
        return _playersNames;
    }
    
    public void Clear()
    {
        _playersNames.Clear();
    } 
}