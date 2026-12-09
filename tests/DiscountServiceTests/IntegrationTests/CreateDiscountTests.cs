namespace DiscountServiceTests.IntegrationTests;

public class CreateDiscountTests(IntegrationFixture fixture) : IntegrationTest(fixture)
{
    [Fact]
    public async Task CreateDiscountTest_ReturnStatusOK_WhenResponseSuccess()
    {
        //Arrange
        Guid productId = Guid.NewGuid();

        var discount = new DiscountProtoModel
        {
            ProductId = productId.ToString(),
            ProductName = "LTD M300FM",
            Description = "My Guitar",
            Percentage = 3,
            MinimumQuantity = 1
        };

        CreateDiscountRequest request = new CreateDiscountRequest()
        {
            Discount = discount
        };

        //Act
        using var call = Client.CreateDiscountAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.NotNull(response);
        Assert.Equal(discount.ProductId, response.ProductId);
        Assert.Equal(discount.ProductName, response.ProductName);
        Assert.Equal(discount.Description, response.Description);
        Assert.Equal(discount.Percentage, response.Percentage);
        Assert.Equal(discount.MinimumQuantity, response.MinimumQuantity);
    }


    
    [Theory]
    [InlineData("invalid-guid", "Guitar", "Electric Guitar", 1, 0)] //incorrect id
    [InlineData("d2719b1e-ee33-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 10, -2)] //negative minQuantity
    [InlineData("d2719b1e-ee33-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 10, 0)] //zero minQuantity
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", -5, 1)] //negative percentage
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "Electric Guitar", 0, 1)] //zero percentage
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "", "Electric Guitar", 5, 1)] //empty name
    [InlineData("d2719b1e-ee35-998b-bb9a-277c89427021", "Guitar", "", 5, 1)] //empty descriprion
    public async Task CreateDiscountTest_InvalidEntity_ShouldThrowInvalidArgument(string productId, string productName, string description, int percentage, int minQuantity)
    {
        //Arrange
        var discount = new DiscountProtoModel
        {
            ProductId = productId,
            ProductName = productName,
            Description = description,
            Percentage = percentage,
            MinimumQuantity = minQuantity
        };

        CreateDiscountRequest request = new CreateDiscountRequest()
        {
            Discount = discount
        };


        //Act
        var exception = await Assert.ThrowsAsync<RpcException>(async () =>
        {
            await Client.CreateDiscountAsync(request);
        });


        //Assert
        Assert.Equal(StatusCode.InvalidArgument, exception.StatusCode);
    }


    [Fact]
    public async Task CreateDiscount_ReturnsStatusAlreadyExists_WhenDiscountAlreadyExists()
    {
        //Arrange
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

        var discountCopy = new DiscountProtoModel
        {
            ProductId = productId.ToString(),
            ProductName = "LTD M300FM",
            Description = "My Guitar",
            Percentage = 3,
            MinimumQuantity = 1
        };

        CreateDiscountRequest request = new CreateDiscountRequest()
        {
            Discount = discountCopy
        };

        //Act
        var exception = await Assert.ThrowsAsync<RpcException>(async () =>
        {
            await Client.CreateDiscountAsync(request);
        });

        //Assert
        Assert.Equal(StatusCode.AlreadyExists, exception.StatusCode);
    }
}
