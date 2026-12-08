namespace BasketServiceTests.IntegrationTests.Infrastructure;

[Collection(nameof(IntegrationFixtureCollection))]
public class IntegrationTest(IntegrationFixture integrationFixture) : IAsyncLifetime
{
    public IntegrationFixture IntegrationFixture { get; } = integrationFixture;
    public HttpClient Client => IntegrationFixture.Client;
    public required IServiceScope Scope { get; set; }
    public IServiceProvider Services => Scope.ServiceProvider;


    protected void SetupDiscountClientMock(List<DiscountModel> coupons)
    {
        var response = new GetDiscountsResponse();
        response.Discounts.AddRange(coupons);

        IntegrationFixture.App.DiscountClientMock
            .Setup(x => x.GetDiscountsAsync(
                It.IsAny<GetDiscountsRequest>(),
                It.IsAny<CallOptions>()))
            .Returns(CreateAsyncUnaryCall(response));
    }

    private AsyncUnaryCall<T> CreateAsyncUnaryCall<T>(T response)
    {
        return new AsyncUnaryCall<T>(
            Task.FromResult(response),
            Task.FromResult(new Metadata()),
            () => Status.DefaultSuccess,
            () => new Metadata(),
            () => { });
    }


    public Task InitializeAsync()
    {
        Scope = IntegrationFixture.App.Services.CreateScope();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Scope.Dispose();
        return Task.CompletedTask;
    }
}