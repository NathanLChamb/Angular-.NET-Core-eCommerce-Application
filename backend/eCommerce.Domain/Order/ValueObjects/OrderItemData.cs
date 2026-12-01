using eCommerce.Domain.Carts.ValueObjects;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;

namespace eCommerce.Domain.Order.ValueObjects
{
    public sealed record OrderItemData(
        int ProductVariantId,
        ProductSnapshot Product,
        Price UnitPrice,
        int Quantity);
}
