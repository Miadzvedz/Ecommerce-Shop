namespace BasketServiceTests.IntegrationTests.Infrastructure;

public class IntegrationFixture : IAsyncLifetime
{
    private MongoDbRunner? _runner;
    public required HttpClient Client { get; set; }
    public required MockApp App { get; set; }
    public IServiceProvider Services => App.Services;

    public Task InitializeAsync()
    {
        _runner = MongoDbRunner.Start();
        App = new MockApp(_runner.ConnectionString);
        Client = App.CreateClient();

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        _runner?.Dispose();

        return Task.CompletedTask;
    }
}
