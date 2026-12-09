namespace Discount.Contracts.Interfaces;

public interface IDiscountManagementClient :
    IDiscountReader,
    IBatchDiscountReader,
    IDiscountCreator,
    IDiscountUpdater,
    IDiscountDeleter
{
}
