using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Enums.TakeResult;
using VikingIsland.Core.Models.Player;
using VikingIsland.Core.Models.World;

namespace VikingIsland.Core.Services;

public class AxeTakeService
{
    public TakeResult Take(
        Axe axe,
        PlayerObject player)
    {
        if (player.PickedAxe)
            return TakeResult.AlreadyPickedAxe;

        if (axe.Remaining <= 0 ||
            axe.SubTypeHexCell == SubTypeHexCell.AxeDefault)
        {
            return TakeResult.NotAvailable;
        }

        var axeCount = player.Inventory.GetCount(ResourceType.Axe);

        if (axeCount < axe.RequiredAxes)
            return TakeResult.NotEnoughAxes;

        player.PickedAxe = true;

        player.Score += axe.Score;

        axe.Remaining = 0;
        axe.ChangeType(SubTypeHexCell.AxeDefault);

        return TakeResult.Success;
    }
}