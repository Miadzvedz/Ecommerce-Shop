namespace Discount.Contracts.Interfaces;

public interface IBatchDiscountReader
{
    Task<List<DiscountDto>> GetDiscountsAsync(List<string> productIds, CancellationToken cancellationToken);
}
