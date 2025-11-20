namespace WebApplication1.Dtos.Purchases;

public record PurchaseItemDto(int ProductId, string ProductName, string Category, int Quantity, decimal UnitPrice, decimal LineTotal);

