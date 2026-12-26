using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Models;
using VikingIsland.MAUI.Mappers;

namespace VikingIsland.MAUI.Rendering;

public class HeroRender(AbsoluteLayout map,
    GameSession currentSession,
    double w,
    double h)
{
    public void RenderHeroes(HexTail hexCell, double left, double top, int z)
    {
        var heroes = currentSession.Players
            .Where(p => hexCell.Occupants.Contains(p.Id))
            .ToList();

        var positions = heroes.Count switch
        {
            1 => new[]
            {
                (X: 0.50, Y: 0.55)
            },

            2 => new[]
            {
                (X: 0.32, Y: 0.55),
                (X: 0.68, Y: 0.55)
            },

            3 => new[]
            {
                (X: 0.50, Y: 0.35),
                (X: 0.32, Y: 0.68),
                (X: 0.68, Y: 0.68)
            },

            4 => new[]
            {
                (X: 0.32, Y: 0.38),
                (X: 0.68, Y: 0.38),
                (X: 0.32, Y: 0.70),
                (X: 0.68, Y: 0.70)
            },

            _ => Array.Empty<(double X, double Y)>()
        };

        var imageWidth = heroes.Count switch
        {
            1 => 60,
            2 => 55,
            3 => 50,
            4 => 45,
            _ => 0
        };

        var imageHeight = imageWidth * 900.0 / 700.0;

        for (var i = 0; i < heroes.Count; i++)
        {
            var hero = heroes[i];

            var image = new Image
            {
                Source = HeroMapping.Map[hero.Color],
                Aspect = Aspect.AspectFit,
                InputTransparent = true,
                ZIndex = z + 2
            };

            var x = left + positions[i].X * w - imageWidth / 2;
            var y = top + positions[i].Y * h - imageHeight / 2;

            AbsoluteLayout.SetLayoutBounds(
                image,
                new Rect(x, y, imageWidth, imageHeight));

            map.Children.Add(image);
        }
    }
}