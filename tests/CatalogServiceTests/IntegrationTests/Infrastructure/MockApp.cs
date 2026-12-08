namespace CatalogServiceTests.IntegrationTests.Infrastructure;

public class MockApp(string connectionDatabase) : WebApplicationFactory<Program>
{
    private readonly string _connectionDatabase = connectionDatabase;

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
