using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

/// <summary>Loads a client's cart with everything pricing and checkout need.</summary>
public sealed class CartLoader(MedicalDbContext db)
{
    public async Task<Cart> GetOrCreateCartAsync(string labClientId, CancellationToken cancellationToken)
    {
        var cart = await GetCartWithItemsOrDefaultAsync(labClientId, cancellationToken);
        if (cart is not null)
            return cart;

        cart = new Cart { LabClientId = labClientId };
        db.Carts.Add(cart);
        await db.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task<Cart> GetCartWithItemsAsync(string labClientId, CancellationToken cancellationToken) =>
        await GetCartWithItemsOrDefaultAsync(labClientId, cancellationToken)
        ?? throw new ApplicationBadRequestException("Cart is empty.");

    private Task<Cart?> GetCartWithItemsOrDefaultAsync(string labClientId, CancellationToken cancellationToken) =>
        db.Carts
            .Include(c => c.Coupon)
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(c => c.LabClientId == labClientId, cancellationToken);
}
