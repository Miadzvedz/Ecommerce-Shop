namespace CatalogServiceTests.IntegrationTests.Infrastructure;

public class MockApp : WebApplicationFactory<Program>
{
    private readonly string _connectionDatabase;
    public MockApp(string connectionDatabase)
    {
        _connectionDatabase = connectionDatabase;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(cfg =>
        {
            cfg.ConfigureMarten(opt =>
            {
                opt.Connection(_connectionDatabase);
            });
        });
    }
}
