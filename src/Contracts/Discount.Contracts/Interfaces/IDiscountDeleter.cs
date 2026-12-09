namespace Discount.Contracts.Interfaces;

public interface IDiscountDeleter
{
    Task<DiscountDto> DeleteDiscountAsync(string productId);
}
