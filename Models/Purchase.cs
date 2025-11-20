namespace WebApplication1.Models;

public class Purchase
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime PurchasedAt { get; set; }
    public decimal TotalAmount { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
}

