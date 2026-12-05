using MiniHttpServer.Configuration;
using MiniHttpServer.Framework.Framework;
using MiniHttpServer.Framework.Framework.Configuration;
using MiniHttpServer.Framework.Framework.Configuration.Loaders;
using MiniHttpServer.Framework.Framework.Services;
using MiniHttpServer.Framework.Framework.Storages;
using MiniHttpServer.HtmlTemplating;
using MiniHttpServer.HtmlTemplating.Abstractions;
using MiniHttpServer.ORM;
using MiniHttpServer.ORM.Abstractions;
using MiniHttpServer.ORM.Driver;
using MiniHttpServer.Repositories;
using MiniHttpServer.Services;
using MiniHttpServer.Terminal;
using static MiniHttpServer.Constants;

namespace MiniHttpServer;

public class ApplicationBuilder
{
    private static readonly bool IsDockerApp =
        Environment.GetEnvironmentVariable(EnvironmentVariableName) != null;
    
    private async Task<IOrmContext> CreateOrmContext<T>() 
        where T: DbSettings, new()
    {
        T settings;
        
        if (IsDockerApp)
            settings = EnvConfigurationLoader.Load<T>();
        
        else
            settings = await JsonConfigurationLoader.LoadAsync<T>
                    (LocalSettingsFile, DbSectionName);
        
        if(settings == null)
            throw new InvalidOperationException($"Не удалось загрузить настройки базы данных");
        
        var connectionString = settings.ConnectionString;

        IDbDriver driver = new NpgsqlDbDriver(connectionString);

        return new OrmContext(driver);
    }

    private async Task<AppStorage> CreateServiceStorage()
    {
        var ormContext = await CreateOrmContext<DbSettings>();

        var storage = new AppStorage();

        var repository = new CardRepository(ormContext);
        IHtmlTemplateRenderer render = new HtmlTemplateRenderer();
        var resourceService = new ResourceService();

        var cardFilterService = await FilterCardsService.Create(repository, render);
        var cardModalService = new CardModalService(repository, render);

        storage.Add(repository);
        storage.Add(render);
        storage.Add(resourceService);
        storage.Add(cardFilterService);
        storage.Add(cardModalService);

        return storage;
    }

    private async Task<FrameworkBuilder> CreateServerBuilder<T>() where T : ServerSettings, new()
    {
        var storage = await CreateServiceStorage();
        
        return await FrameworkBuilder.CreateBuilder
            (LocalSettingsFile, ServerSectionName, storage , IsDockerApp);
    }

    public async Task Build()
    {
        var builder = await CreateServerBuilder<ServerSettings>();
        var server = builder.Server;

        TerminalUi.PrintMenu();

        await ListenTerminal(server);
    }

    private async Task ListenTerminal(HttpServer server)
    {
        while (true)
        {
            var shouldContinue = await TerminalCommand.CommandProcessing(server);

            if (shouldContinue) continue;

            await server.StopAsync();
            return;
        }
    }
}