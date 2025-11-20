using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.Purchases;

public class PurchaseItemRequest
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    [Range(0.01, double.MaxValue)]
    public decimal? UnitPrice { get; set; }
}

