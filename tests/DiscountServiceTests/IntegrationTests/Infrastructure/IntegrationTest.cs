namespace DiscountServiceTests.IntegrationTests.Infrastructure;

[Collection(nameof(IntegrationFixtureCollection))]
public abstract class IntegrationTest : IAsyncLifetime
{
    protected readonly IntegrationFixture Fixture;
    protected DiscountProtoService.DiscountProtoServiceClient Client => Fixture.Client;
    protected IServiceProvider Services => Scope.ServiceProvider;
    protected IServiceScope Scope { get; private set; } = default!;
    protected DiscountContext DbContext => Services.GetRequiredService<DiscountContext>();

    protected IntegrationTest(IntegrationFixture fixture)
    {
        Fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        await Fixture.ResetDatabaseAsync();
        Scope = Fixture.App.Services.CreateScope();
    }

    public Task DisposeAsync()
    {
        Scope.Dispose();
        return Task.CompletedTask;
    }
}