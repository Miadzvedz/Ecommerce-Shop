namespace CatalogServiceTests.IntegrationTests.Infrastructure;


[Collection(nameof(IntegrationFixtureCollection))]
public abstract class IntegrationTest(IntegrationFixture fixture) : IAsyncLifetime
{
    protected HttpClient Client => fixture.Client;
    protected IServiceScope? Scope { get; set; }
    protected IServiceProvider Services => Scope!.ServiceProvider;

    public Task InitializeAsync()
    {
        Scope = fixture.App.Services.CreateScope();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Scope?.Dispose();
        return Task.CompletedTask;
    }
}