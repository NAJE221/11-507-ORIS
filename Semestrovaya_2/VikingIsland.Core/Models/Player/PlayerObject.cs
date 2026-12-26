    using VikingIsland.Core.Enums.Player;
    using VikingIsland.Core.Enums.Shield;
    using VikingIsland.Core.Models.Fjord;
    using VikingIsland.Core.Models.World;

    namespace VikingIsland.Core.Models.Player;

    public class PlayerObject(
        string name,
        ColorPlayer color,
        PlayerInventory inventory,
        FjordBoard fjordBoard,
        string id)
    {
        public string Id { get; } = id;
        
        public string Name { get; } = name;
        
        public ColorPlayer Color { get; } = color;
        
        public int Score { get; set; } = 0;
        
        public Dictionary<ShieldType, bool> Shields { get; } = new()
        {
            [ShieldType.DoubleViking] = false,
            [ShieldType.OccupiedCell] = false,
            [ShieldType.DoubleResource] = false
        };
        
        public HashSet<TowerPair> CapturedTowerPairs { get; } = [];
        
        public Dictionary<(int Column, int Row), int> CapturedCastles { get; set; } = new();
        
        public PlayerInventory Inventory { get; } = inventory;

        public int RemainingHeroes { get; set; } = 13;
        
        public bool PickedAxe { get; set; } = false; 
        
        public FjordBoard FjordBoard { get; } = fjordBoard;
    }