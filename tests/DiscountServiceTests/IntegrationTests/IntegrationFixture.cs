namespace DiscountServiceTests.IntegrationTests;

public class IntegrationFixture : IAsyncLifetime
{
    private readonly SqliteConnection _connection = default!;
    public required DiscountProtoService.DiscountProtoServiceClient Client { get; set; }
    public required MockApp App { get; set; }


    public IntegrationFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        App = new MockApp(_connection);

        //create grpc client
        HttpClient сlient = App.CreateClient();
        Uri baseAdress = сlient.BaseAddress!;
        GrpcChannelOptions options = new GrpcChannelOptions() { HttpClient = сlient };
        GrpcChannel channel = GrpcChannel.ForAddress(baseAdress, options);
        Client = new DiscountProtoService.DiscountProtoServiceClient(channel);

        //create table in db for tests
        using IServiceScope scope = App.Services.CreateScope();
        DiscountContext db = scope.ServiceProvider.GetRequiredService<DiscountContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        App?.Dispose();

        if (_connection != null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }
    }

    public async Task ResetDatabaseAsync()
    {
        using IServiceScope serviceScope = App.Services.CreateScope();
        DiscountContext dbContext = serviceScope.ServiceProvider.GetRequiredService<DiscountContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();
    }
}

public class MockApp : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;
    public MockApp(SqliteConnection connection)
    {
        _connection = connection;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(cfg =>
        {
            //remove all db settings
            cfg.RemoveAll<DbContextOptions<DiscountContext>>();
            cfg.RemoveAll<IDbContextOptionsConfiguration<DiscountContext>>();

            //use connection object
            cfg.AddDbContext<DiscountContext>(options =>
                options.UseSqlite(_connection));
        });
    }
}

[CollectionDefinition(nameof(IntegrationFixtureCollection))]
public class IntegrationFixtureCollection : ICollectionFixture<IntegrationFixture>
{

}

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