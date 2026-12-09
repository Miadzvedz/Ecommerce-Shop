namespace BasketServiceTests.IntegrationTests.Infrastructure;

public class MockApp(string connectionDatabase) : WebApplicationFactory<Program>
{
    private readonly string _connectionDatabase = connectionDatabase;
    public Mock<DiscountProtoService.DiscountProtoServiceClient> DiscountClientMock { get; private set; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(cfg =>
        {
            cfg.AddSingleton<IMongoClient>(new MongoClient(_connectionDatabase));
            cfg.Configure<IMongoClient>(opt =>
                opt.GetDatabase("db").GetCollection<ShoppingCart>("baskets"));

            cfg.AddScoped<IBasketRepository, BasketRepository>();

            // remove real grpc client from basket.api 
            var descriptor = cfg.SingleOrDefault(d => d.ServiceType == typeof(DiscountProtoService.DiscountProtoServiceClient));
            if (descriptor != null)
            {
                cfg.Remove(descriptor);
            }

            cfg.AddSingleton(DiscountClientMock.Object);
        });
    }
}
