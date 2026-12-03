namespace Discount.Contracts.Interfaces;

public interface IBatchDiscountReader
{
    public record DiscountDto(string ProductId, int MinimumQuantity, int Percentage);
    Task<List<DiscountDto>> GetDiscountsAsync(List<string> productIds, CancellationToken cancellationToken);
}
