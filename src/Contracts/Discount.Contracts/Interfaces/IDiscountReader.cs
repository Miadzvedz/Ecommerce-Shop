namespace Discount.Contracts.Interfaces;

public interface IDiscountReader
{
    Task<DiscountDto> GetDiscountAsync(string productId, CancellationToken cancellationToken);
}
