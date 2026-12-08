namespace DiscountServiceTests.IntegrationTests.Infrastructure;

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
