namespace DiscountServiceTests.IntegrationTests;

public class GetDiscountTests(IntegrationFixture integrationFixture) : IntegrationTest(integrationFixture)
{
    private readonly DiscountProtoService.DiscountProtoServiceClient _discountClient;

    [Fact]
    public async Task GetDiscount_ReturnStatusOK_WhenResponseSuccess()
    {

    }
}