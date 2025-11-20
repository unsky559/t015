namespace WebApplication1.Dtos.Purchases;

public record PurchaseDto(
    int Id,
    string Number,
    DateTime PurchasedAt,
    decimal TotalAmount,
    int CustomerId,
    string CustomerName,
    IReadOnlyCollection<PurchaseItemDto> Items);

