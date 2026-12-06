namespace DiscountServiceTests.IntegrationTests;

public class GetDiscountsTests(IntegrationFixture fixture) : IntegrationTest(fixture)
{
    [Fact]
    public async Task GetDiscounts_ReturnStatusOK_WhenResponseSuccess()
    {
        // Arrange
        Guid[] guids = { Guid.NewGuid(), Guid.NewGuid() };

        List<DiscountModel> discountList = new List<DiscountModel>()
        {
            new() 
            {
                ProductId = guids[0],
                ProductName = "LTD M300FM",
                Description = "Guitar 1",
                Percentage = 3,
                MinimumQuantity = 1
            },
            new()
            {
                ProductId = guids[1],
                ProductName = "Cort X-2",
                Description = "Guitar 2",
                Percentage = 3,
                MinimumQuantity = 1
            },
        };

        await DbContext.Discounts.AddRangeAsync(discountList);
        await DbContext.SaveChangesAsync();

        var request = new GetDiscountsRequest()
        {
            ProductIds = { guids.Select(x => x.ToString()) }
        };

        //Act
        using var call = Client.GetDiscountsAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.NotNull(response);
        Assert.Equal(StatusCode.OK, status.StatusCode);
        Assert.Equal(discountList.Count, response.Discounts.Count);

        var responseDictionry = response.Discounts.ToDictionary(x => x.ProductId);

        foreach (var discount in discountList)
        {
            var actual = Assert.Contains(discount.ProductId.ToString(), responseDictionry);

            Assert.Equal(discount.ProductName, actual.ProductName);
            Assert.Equal(discount.Description, actual.Description);
            Assert.Equal(discount.Percentage, actual.Percentage);
            Assert.Equal(discount.MinimumQuantity, actual.MinimumQuantity);
        }
    }



    [Fact]
    public async Task GetDiscounts_ReturnNoDiscount_WhenDiscountNotFound()
    {
        // Arrange
        var request = new GetDiscountsRequest()
        {
            ProductIds = { new List<string>() 
            { 
                Guid.NewGuid().ToString(),
                Guid.NewGuid().ToString() 
            } }
        };

        //Act
        using var call = Client.GetDiscountsAsync(request);
        var response = await call.ResponseAsync;
        var status = call.GetStatus();

        //Assert
        Assert.NotNull(response);
        Assert.Equal(StatusCode.OK, status.StatusCode);
        Assert.Equal(discountList.Count, response.Discounts.Count);

        var responseDictionry = response.Discounts.ToDictionary(x => x.ProductId);

        foreach (var discount in discountList)
        {
            var actual = Assert.Contains(discount.ProductId.ToString(), responseDictionry);

            Assert.Equal(discount.ProductName, actual.ProductName);
            Assert.Equal(discount.Description, actual.Description);
            Assert.Equal(discount.Percentage, actual.Percentage);
            Assert.Equal(discount.MinimumQuantity, actual.MinimumQuantity);
        }
    }


}
