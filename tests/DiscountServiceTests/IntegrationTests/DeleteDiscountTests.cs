namespace DiscountServiceTests.IntegrationTests;

public class DeleteDiscountTests(IntegrationFixture fixture) : IntegrationTest(fixture)
{
    [Fact]
    public async Task DeleteDiscountTest_ReturnStatusOK_WhenDiscountIsFound()
    {
        //Arrange
        Guid productId = Guid.NewGuid();

        var discount = new DiscountModel
        {
            ProductId = productId,
            ProductName = "LTD M300FM",
            Description = "My Guitar",
            Percentage = 3,
            MinimumQuantity = 1
        };

        DeleteDiscountRequest request = new DeleteDiscountRequest()
        {
            ProductId = productId.ToString()
        };

        //Act

        await DbContext.Discounts.AddAsync(discount);
        await DbContext.SaveChangesAsync();

        using var call = Client.DeleteDiscountAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.Equal(StatusCode.OK, status.StatusCode);
    }


    [Fact]
    public async Task DeleteDiscountTest_ReturnStatusNotFound_WhenDiscountIsNotFound()
    {
        //Arrange
        Guid productId = Guid.NewGuid();

        DeleteDiscountRequest request = new DeleteDiscountRequest()
        {
            ProductId = productId.ToString()
        };

        //Act
        var exception = await Assert.ThrowsAsync<RpcException>(async () =>
        {
            await Client.DeleteDiscountAsync(request);
        });

        //Assert
        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
    }
}
