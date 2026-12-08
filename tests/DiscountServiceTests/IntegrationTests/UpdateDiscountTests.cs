namespace DiscountServiceTests.IntegrationTests;

public class UpdateDiscountTests(IntegrationFixture fixture) : IntegrationTest(fixture)
{
    [Fact]
    public async Task UpdateDiscounts_ReturnStatusOK_WhenDiscountIsFound()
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

        var updtaeDiscount = new DiscountProtoModel
        {
            Id = discount.Id,
            ProductId = productId.ToString(),
            ProductName = "Cort X-2",
            Description = "Guitar 2",
            Percentage = 5,
            MinimumQuantity = 2
        };

        var request = new UpdateDiscountRequest()
        {
            Discount = updtaeDiscount
        };

        //Act
        var call = Client.UpdateDiscountAsync(request);
        await call;
        var status = call.GetStatus();

        //Assert
        Assert.Equal(StatusCode.OK, status.StatusCode);
    }

    [Fact]
    public async Task UpdateDiscountTest_ReturnStatusNotFound_WhenDiscountIsNotFound()
    {
        //Arrange
        Guid productId = Guid.NewGuid();

        var updtaeDiscount = new DiscountProtoModel
        {
            ProductId = productId.ToString(),
            ProductName = "Cort X-2",
            Description = "Guitar 2",
            Percentage = 5,
            MinimumQuantity = 2
        };

        var request = new UpdateDiscountRequest()
        {
            Discount = updtaeDiscount
        };

        //Act
        var exception = await Assert.ThrowsAsync<RpcException>(async () =>
        {
            await Client.UpdateDiscountAsync(request);
        });

        //Assert
        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
    }


    [Theory]
    [InlineData("invalid-guid", "Guitar", "Electric Guitar", 1, 0)] //incorrect id
    [InlineData("d2719b1e-ee33-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 10, -2)] //negative minQuantity
    [InlineData("d2719b1e-ee33-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 10, 0)] //zero minQuantity
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", -5, 1)] //negative percentage
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 0, 1)] //zero percentage
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "", "Electric Guitar", 5, 1)] //empty name
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "", 5, 1)] //empty descriprion
    public async Task UpdateDiscountTest_InvalidEntity_ShouldThrowInvalidArgument(string productId, string productName, string description, int percentage, int minQuantity)
    {
        //Arrange
        Guid id = Guid.NewGuid();

        var discount = new DiscountModel()
        {
            ProductId = id,
            ProductName = "LTD M300FM",
            Description = "My Guitar",
            Percentage = 3,
            MinimumQuantity = 1
        };

        await DbContext.Discounts.AddAsync(discount);
        await DbContext.SaveChangesAsync();

        var updtaeDiscount = new DiscountProtoModel
        {
            ProductId = productId,
            ProductName = productName,
            Description = description,
            Percentage = percentage,
            MinimumQuantity = minQuantity
        };

        var request = new UpdateDiscountRequest()
        {
            Discount = updtaeDiscount
        };

        //Act
        var exception = await Assert.ThrowsAsync<RpcException>(async () =>
        {
            await Client.UpdateDiscountAsync(request);
        });

        //Assert
        Assert.Equal(StatusCode.InvalidArgument, exception.StatusCode);
    }
}
