using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.Customers;

public class UpdateCustomerRequest
{
    [Required]
    [MaxLength(256)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDate { get; set; }

    [Required]
    public DateOnly RegisteredAt { get; set; }
}

