using VikingIsland.Core.Enums.Player;

namespace VikingIsland.MAUI.Mappers;

public static class HeroMapping
{
    public static Dictionary<ColorPlayer, string> Map = new()
    {
        [ColorPlayer.Blue] = "spearman.png",
        [ColorPlayer.Red] = "swordsman.png",
        [ColorPlayer.Gray] = "axeman.png",
        [ColorPlayer.Yellow] = "archer.png",
    };
}