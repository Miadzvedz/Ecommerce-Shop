namespace BasketServiceTests.IntegrationTests.Infrastructure;


[Collection(nameof(IntegrationFixtureCollection))]
public abstract class IntegrationTest(IntegrationFixture fixture) : IAsyncLifetime
{
    protected HttpClient Client => fixture.Client;
    protected IServiceScope? Scope { get; set; }
    protected IServiceProvider Services => Scope!.ServiceProvider;


    protected void SetupDiscountClientMock(List<DiscountModel> coupons)
    {
        var response = new GetDiscountsResponse();
        response.Discounts.AddRange(coupons);

        fixture.App.DiscountClientMock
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
        Scope = fixture.App.Services.CreateScope();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Scope?.Dispose();
        return Task.CompletedTask;
    }
}