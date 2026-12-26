using Microsoft.Maui.Controls.Shapes;
using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models;
using VikingIsland.MAUI.Mappers;

namespace VikingIsland.MAUI.Rendering;

public class MapRenderer(
    AbsoluteLayout map,
    GameSession session,
    double w,
    double h)
{
    private readonly List<RenderedHex> _renderedHexes = [];
    private readonly HeroRender _heroRender = new(map,session, w, h);
    
    public IReadOnlyList<RenderedHex> RenderedHexes => _renderedHexes;

    
    public void UpdateHex(
        int column,
        int row,
        SubTypeHexCell type)
    {
        var renderedHex = _renderedHexes.FirstOrDefault(
            h => h.Cell.Column == column &&
                 h.Cell.Row == row);

        if (renderedHex is null)
            return;

        var imageName = HexCellImageMapping.Map(type);

        renderedHex.Cell.SubTypeHexCell = type;
        renderedHex.Cell.Image = imageName;

        renderedHex.Image.Source = imageName;
    }
    
    public void RenderMap()
    {
        map.Children.Clear();
        _renderedHexes.Clear();

        const double stepXFactor = 0.758;
        const double stepYFactor = 1.0;

        var stepX = w * stepXFactor;
        var stepY = h * stepYFactor;

        foreach (var hexCell in session.Hexes)
        {
            var x = hexCell.Column * stepX;
            var y = hexCell.Row * stepY +
                    (hexCell.Column % 2 != 0 ? stepY / 2.0 : 0);

            RenderHexOnMap(hexCell, x, y);
        }

        var maxX = 0.0;
        var maxY = 0.0;

        foreach (var child in map.Children)
        {
            var bounds = map.GetLayoutBounds(child);

            if (bounds.Right > maxX)
                maxX = bounds.Right;

            if (bounds.Bottom > maxY)
                maxY = bounds.Bottom;
        }

        map.WidthRequest = maxX;
        map.HeightRequest = maxY;
    }

    private void RenderHexOnMap(HexTail hexCell, double x, double y)
    {
        var order = hexCell.Row * 2 +
                    (hexCell.Column % 2 != 0 ? 1 : 0);

        var z = order * 2;

        var image = new Image
        {
            Source = HexCellImageMapping.Map(hexCell.SubTypeHexCell),
            Aspect = Aspect.Fill,
            InputTransparent = true,
            ZIndex = z
        };

        AbsoluteLayout.SetLayoutBounds(
            image,
            new Rect(x, y, 132, 116));

        map.Children.Add(image);

        var left = x + 132 * 40.0 / 1240;
        var top = y + 116 * 30.0 / 1010;

        var frame = new Polygon
        {
            Points = new PointCollection
            {
                new(0, h / 2),
                new(w / 4, 0),
                new(w * 0.75, 0),
                new(w, h / 2),
                new(w * 0.75, h),
                new(w / 4, h)
            },
            StrokeThickness = 0,
            Fill = hexCell.Occupants.Count != 0
                ? Color.FromArgb("#40000000")
                : Colors.Transparent,
            ZIndex = z + 1
        };
        
        AbsoluteLayout.SetLayoutBounds(
            frame,
            new Rect(left, top, w, h));

        map.Children.Add(frame);
        
        var center = new Point(
            left + w / 2.0,
            top + h / 2.0);
        
        _heroRender.RenderHeroes(hexCell, left, top, z);
        
        _renderedHexes.Add(
            new RenderedHex(hexCell, center, frame, image));;
    }
}

public record RenderedHex(
    HexTail Cell,
    Point Center,
    Polygon Frame,
    Image Image);