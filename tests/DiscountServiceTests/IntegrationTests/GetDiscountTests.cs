namespace DiscountServiceTests.IntegrationTests;

public class GetDiscountTests(IntegrationFixture fixture) : IntegrationTest(fixture)
{
    [Fact]
    public async Task GetDiscount_ReturnStatusOK_WhenResponseSuccess()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        var discount = new DiscountModel() 
        {
            ProductId = productId,
            ProductName = "LTD M300FM",
            Description = "My Guitar",
            Percentage = 3,
            MinimumQuantity = 1
        };

        await DbContext.Discounts.AddAsync(discount);
        await DbContext.SaveChangesAsync();

        var request = new GetDiscountRequest()
        {
            ProductId = productId.ToString(),
        };

        //Act
        using var call = Client.GetDiscountAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.NotNull(response);
        Assert.Equal(discount.ProductId.ToString(), response.ProductId);
        Assert.Equal(discount.ProductName, response.ProductName);
        Assert.Equal(discount.Description, response.Description);
        Assert.Equal(discount.Percentage, response.Percentage);
        Assert.Equal(discount.MinimumQuantity, response.MinimumQuantity);
        Assert.Equal(StatusCode.OK, status.StatusCode);
    }

    [Fact]
    public async Task GetDiscount_ReturnNoDiscount_WhenDiscountNotFound()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        var noDiscount = DiscountModel.NoDiscount(productId);

        var request = new GetDiscountRequest()
        {
            ProductId = productId.ToString(),
        };

        //Act
        using var call = Client.GetDiscountAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.Equal(StatusCode.OK, status.StatusCode);
        Assert.Equal(noDiscount.ProductId.ToString(), response.ProductId);
    }
}