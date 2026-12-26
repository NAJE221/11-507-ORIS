using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models;

namespace VikingIsland.Core.Services;

public class HexSearchService
{
    public List<HexTail> GetConnectedObjects(List<HexTail> heroes, SubTypeHexCell objectType)
    {
        return heroes
            .SelectMany(h => h.Neighbors)
            .Where(h => h.SubTypeHexCell == objectType)
            .Distinct()
            .ToList();
    }

    public List<HexTail> GetConnectedHeroes(HexTail start, string playerId)
    {
        var visited = new HashSet<HexTail> { start };
        var stack = new Stack<HexTail>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            foreach (var neighbor in current.Neighbors)
            {
                if (neighbor.Occupants.Contains(playerId) && visited.Add(neighbor))
                    stack.Push(neighbor);
            }
        }

        return visited.ToList();
    }
}