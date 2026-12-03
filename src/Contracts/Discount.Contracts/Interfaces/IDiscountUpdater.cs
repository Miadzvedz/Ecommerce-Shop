namespace Discount.Contracts.Interfaces;

public interface IDiscountUpdater
{
    Task<DiscountDto> UpdateDiscountAsync(int id, string productId, string productName, string description, int precentage, int minimumQuantity, CancellationToken cancellationToken);
}
