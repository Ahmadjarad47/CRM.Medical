namespace CRM.Medical.API.Contracts.Store;

public sealed record AddCartItemRequest(int ProductId, int Quantity);
