
using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models.Player;

namespace VikingIsland.MAUI.Rendering;

// TODO выводить счёт игрока.
public class PlayersProfilesRenderer(VerticalStackLayout container)
{
    private View CreateProfile(PlayerObject player)
    {
        var profile = new Grid
        {
            WidthRequest = 300,
            HeightRequest = 200
        };

        var background = new Image
        {
            Source = "player_profile.png",
            Aspect = Aspect.Fill,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };

        var name = new Label
        {
            Text = player.Name,
            FontSize = 14,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Start,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 60, 0, 3)
        };
        
        var heroesLabel = new Label
        {
            Text = $"Герои: {player.RemainingHeroes}",
            FontSize = 11,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Start,
            Margin = new Thickness(0, 76, 0, 10)
        };
        
        var resourcesLeft = new Label
        {
            Text =
        $"Дерево: {player.Inventory.GetCount(ResourceType.Forest)}\n" +
        $"Овцы: {player.Inventory.GetCount(ResourceType.Sheep)}\n" +
        $"Золото: {player.Inventory.GetCount(ResourceType.Golden)}\n" +
        $"Дома: {player.Inventory.GetCount(ResourceType.Home)}",

            FontSize = 10,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Start,
            HorizontalTextAlignment = TextAlignment.Start,
        };

        var resourcesRight = new Label
        {
            Text =
                $"Башни: {player.Inventory.GetCount(ResourceType.Tower)}\n" +
                $"Замки: {player.Inventory.GetCount(ResourceType.Castle)}\n" +
                $"Драккары: {player.Inventory.GetCount(ResourceType.Drakkar)}\n" +
                $"Топоры: {player.Inventory.GetCount(ResourceType.Axe)}",

            FontSize = 10,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Start,
            HorizontalTextAlignment = TextAlignment.Start,
        };

        var resourcesGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 10,
            Margin = new Thickness(0, 90, 0, 0),
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Start
        };

        resourcesGrid.Add(resourcesLeft, 0, 0);
        resourcesGrid.Add(resourcesRight, 1, 0);
        
        profile.Children.Add(background);
        
        profile.Children.Add(name);
        
        profile.Children.Add(heroesLabel);
        profile.Children.Add(resourcesGrid);

        return profile;
    }

    public void RenderProfiles(PlayerObject[] players)
    {
        container.Children.Clear();

        foreach (var player in players)
        {
            container.Children.Add(CreateProfile(player));
        }
    }
}
