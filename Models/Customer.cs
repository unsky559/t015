namespace WebApplication1.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public DateOnly RegisteredAt { get; set; }

    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}

