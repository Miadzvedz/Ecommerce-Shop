namespace CatalogServiceTests.IntegrationTests.Infrastructure;

public class IntegrationFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer;
    public required HttpClient Client { get; set; }
    public required MockApp App { get; set; }
    public IServiceProvider Services => App.Services;


    public IntegrationFixture()
    {
        _postgreSqlContainer = new PostgreSqlBuilder("postgres:15.1")
            .WithDatabase("catalog_marten_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();

        App = new MockApp(_postgreSqlContainer.GetConnectionString());
        Client = App.CreateClient();
    }

    public async Task DisposeAsync()
    {
        App?.Dispose();

        if (_postgreSqlContainer != null)
        {
            await _postgreSqlContainer.StopAsync();
        }
    }
}
