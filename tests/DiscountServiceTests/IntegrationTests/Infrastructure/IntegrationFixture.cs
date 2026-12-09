namespace DiscountServiceTests.IntegrationTests.Infrastructure;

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

        //create table in db for tests in memory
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
