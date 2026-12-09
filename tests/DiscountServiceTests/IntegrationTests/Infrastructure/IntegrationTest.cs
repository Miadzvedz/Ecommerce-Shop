namespace DiscountServiceTests.IntegrationTests.Infrastructure;

[Collection(nameof(IntegrationFixtureCollection))]
public abstract class IntegrationTest(IntegrationFixture fixture) : IAsyncLifetime
{
    protected DiscountProtoService.DiscountProtoServiceClient Client => fixture.Client;
    protected IServiceScope? Scope { get; set; }
    protected IServiceProvider Services => Scope!.ServiceProvider;
    protected DiscountContext DbContext => Services.GetRequiredService<DiscountContext>();



    public async Task InitializeAsync()
    {
        await fixture.ResetDatabaseAsync();
        Scope = fixture.App.Services.CreateScope();
    }

    public Task DisposeAsync()
    {
        Scope?.Dispose();
        return Task.CompletedTask;
    }
}