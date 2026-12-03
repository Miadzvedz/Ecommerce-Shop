namespace Discount.Contracts.Interfaces;

public interface IDiscountCreator
{
    Task<DiscountDto> CreateDiscountAsync(string productId, string productName, string description, int precentage, int minimumQuantity, CancellationToken cancellationToken);
}
