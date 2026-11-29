using System.Net;
using MiniHttpServer.Framework.Abstractions;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Factories;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Routing;
using MiniHttpServer.Framework.Services;
using MiniHttpServer.Framework.Storages;

namespace MiniHttpServer.Framework;

public class FrameworkBuilder
{
    public readonly HttpServer Server;

    private FrameworkBuilder(ServerSettings serverSettings, AppStorage storage)
    {
        RouteRegistry.Register();
        
        var listener = new HttpListener();
        
        IResourceService resourceService = new ResourceService();

        Handler controllerHandler = new ControllerHandler(resourceService , storage);
        Handler fileHandler = new StaticFileHandler(resourceService);

        var chain = HandlerChainFactory.AssembleChain(
            fileHandler,
            controllerHandler);

        var prefix = UriFactory.CreateUri(serverSettings).Uri;
    
       
        listener.Prefixes.Add(prefix.ToString());
            
        Server = new HttpServer(listener , chain , serverSettings);
    }

    public static async Task<FrameworkBuilder> CreateBuilder(
        string filePath, 
        string sectionName, 
        AppStorage storage)
    {
        var settings = await JsonConfigurationLoader.LoadAsync<ServerSettings>(filePath, sectionName);

        return new FrameworkBuilder(settings , storage);
    }
}