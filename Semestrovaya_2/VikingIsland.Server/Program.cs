using VikingIsland.Core.Services;
using VikingIsland.Server;
using VikingIsland.Server.Dispatchers;
using VikingIsland.Server.Hubs;
using VikingIsland.Server.Managers;
using VikingIsland.Server.Objects;

var hexSearchService = new HexSearchService();

var tileTakeService = new TileTakeService(
    new HomeTakeService(),
    new TowerTakeService(hexSearchService),
    new CastleService(hexSearchService));

var drakkarTakeService = new DrakkarTakeService();

var axeTakeService = new AxeTakeService();

var connectionHub = new ConnectionHub();
var lobby = new LobbyManager();

var scoreService = new ScoreService();
var gameManager = new GameManager(tileTakeService, drakkarTakeService, axeTakeService, scoreService);

var messageDispatcher = new MessageDispatcher(
    connectionHub,
    lobby,
    gameManager);
    
var server = new ServerObject(
    connectionHub,
    messageDispatcher);

await server.ListenAsync();

