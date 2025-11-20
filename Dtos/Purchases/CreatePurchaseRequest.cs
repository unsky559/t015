using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.Purchases;

public class CreatePurchaseRequest
{
    [Required]
    [MaxLength(32)]
    public string Number { get; set; } = string.Empty;

    [Required]
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int CustomerId { get; set; }

    [MinLength(1)]
    [Required]
    public List<PurchaseItemRequest> Items { get; set; } = new();
}

