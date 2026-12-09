namespace Discount.API.Services;


public class DiscountService(DiscountContext dbContext, ILogger<DiscountService> logger) 
    : DiscountProtoService.DiscountProtoServiceBase
{
    public override async Task<GetDiscountsResponse> GetDiscounts(GetDiscountsRequest request, ServerCallContext context)
    {
        List<Guid> productGuids = request.ProductIds
            .Select(Guid.Parse)
            .ToList();

        List<Models.Discount> foundDiscounts = await dbContext.Discounts
            .Where(x => productGuids.Contains(x.ProductId))
            .ToListAsync(context.CancellationToken);

        List<Models.Discount> discounts = productGuids
            .Select(id => foundDiscounts
            .FirstOrDefault(d => d.ProductId == id) ?? Models.Discount.NoDiscount(id))
            .ToList();

        GetDiscountsResponse response = new GetDiscountsResponse();
        response.Discounts.AddRange(discounts.Adapt<List<DiscountModel>>());

        foreach (var discount in response.Discounts)
        {
            logger.LogInformation(
                "Discount has been obtained for the Id: {Id}", discount.Id);
        }

        return response;
    }

    public override async Task<DiscountModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        Guid id = Guid.Parse(request.ProductId);

        Models.Discount discount = await dbContext.
            Discounts.FirstOrDefaultAsync(c => c.ProductId == id, context.CancellationToken)
            ?? Models.Discount.NoDiscount(id);

        logger.LogInformation("Discount has been obtained for the Id: {discount.Id}", discount.Id);

        return discount.Adapt<DiscountModel>();
    }

    public override async Task<DiscountModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        Models.Discount discount = request.Discount.Adapt<Models.Discount>();

        await dbContext.Discounts.ThrowIfExistsAsync(
            x => x.ProductId == discount.ProductId,
            $"Discount with product_id: {discount.ProductId} already exist",
            context.CancellationToken);

        Models.Discount discountFromDb = dbContext.Discounts.Add(discount).Entity;
        await dbContext.SaveChangesAsync(context.CancellationToken);
         
        logger.LogInformation("Discount is success created. ProductName: {ProductName}", discount.ProductName);

        var model = discountFromDb.Adapt<DiscountModel>();

        return model;      
    }

    public override async Task<Empty> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        Guid parsedId = Guid.Parse(request.ProductId);

        await dbContext.Discounts.DeleteOrThrowAsync(x => x.ProductId == parsedId,
            $"Discount with product_id: {request.ProductId} no found",
            context.CancellationToken);

        await dbContext.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("Discount is successfully deleted. ProductName : {productName}", request.ProductId);

        return new Empty();
    }

    public override async Task<Empty> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        Guid parsedId = Guid.Parse(request.Discount.ProductId);

        await dbContext.Discounts.UpdateOrThrowAsync(x => x.ProductId == parsedId,
            s => s
            .SetProperty(x => x.ProductName, request.Discount.ProductName)
            .SetProperty(x => x.Description, request.Discount.Description)
            .SetProperty(x => x.MinimumQuantity, request.Discount.MinimumQuantity)
            .SetProperty(x => x.Percentage, request.Discount.Percentage),
            $"Discount with product_id: {request.Discount.ProductId} no found",
            context.CancellationToken);

        logger.LogInformation("Discount is success updated. ProductName: {ProductName}", request.Discount.ProductName);

        return new Empty();
    }
}