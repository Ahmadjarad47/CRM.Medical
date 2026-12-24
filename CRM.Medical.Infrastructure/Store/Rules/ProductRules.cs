using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities.Store;

namespace CRM.Medical.Infrastructure.Store.Rules;

internal static class ProductRules
{
    internal static decimal EffectivePrice(Product product) => product.DiscountPrice ?? product.Price;

    internal static void EnsureProductCanBeSold(Product product)
    {
        if (!product.IsActive)
            throw new ApplicationBadRequestException($"Product '{product.Id}' is inactive.");
        if (!product.Category.IsActive)
            throw new ApplicationBadRequestException($"Product '{product.Id}' category is inactive.");
    }

    internal static void ValidateProductPrices(decimal price, decimal? discountPrice)
    {
        if (price < 0)
            throw new ApplicationBadRequestException("Product price cannot be negative.");
        if (discountPrice is < 0)
            throw new ApplicationBadRequestException("Product discount price cannot be negative.");
        if (discountPrice is not null && discountPrice > price)
            throw new ApplicationBadRequestException("Product discount price cannot exceed price.");
    }
}
