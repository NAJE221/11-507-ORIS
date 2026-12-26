using VikingIsland.Core.Abstractions;
using VikingIsland.Core.Enums.Shield;
using VikingIsland.Core.Models.Fjord;
using VikingIsland.MAUI.Mappers;

namespace VikingIsland.MAUI.Rendering;

public class FjordRenderer(
    AbsoluteLayout map,
    FjordBoard fjordBoard,
    double tileWidth,
    double tileHeight)
{
    private const double StepXFactor = 0.73;  
    private const double StepYFactor = 0.97;

    private readonly List<RenderedFjordHex> _renderedHexes = [];

    public IReadOnlyList<RenderedFjordHex> RenderedHexes => _renderedHexes;

    public void Render()
    {
        map.Children.Clear();
        map.WidthRequest = 0;
        map.HeightRequest = 0;
        _renderedHexes.Clear();
        
        foreach (var hex in fjordBoard.Hexes)
        {
            var bounds = GetBounds(hex.Column, hex.Row);
            var z = hex.Row * 100 + hex.Column;

            AddImage(HexCellImageMapping.Map(hex.SubTypeHexCell), bounds, z);

            _renderedHexes.Add(new RenderedFjordHex(hex, bounds.Center));
        }

        foreach (var building in fjordBoard.Buildings)
        {
            var bounds = GetBounds(building.Column, building.Row);
            var z = building.Row * 100 + building.Column;

            AddImage(HexCellImageMapping.Map(building.Type), bounds, z);
        }
    }

    private Rect GetBounds(int column, int row)
    {
        var stepX = tileWidth * StepXFactor;
        var stepY = tileHeight * StepYFactor;

        var offsetY = column % 2 == 0 ? stepY / 2 : 0;

        return new Rect(
            column * stepX,
            row * stepY + offsetY,
            tileWidth,
            tileHeight);
    }

    private void AddImage(ImageSource source, Rect bounds , int zindex)
    {
        var image = new Image
        {
            Source = source,
            Aspect = Aspect.Fill,
            InputTransparent = true,
            ZIndex = zindex
        };

        AbsoluteLayout.SetLayoutBounds(image, bounds);
        map.Children.Add(image);

        map.WidthRequest = Math.Max(map.WidthRequest, bounds.Right);
        map.HeightRequest = Math.Max(map.HeightRequest, bounds.Bottom);
    }
}

public record RenderedFjordHex(HexTail Cell, Point Center);