namespace WebApplication1.Dtos.Customers;

public record CustomerDto(int Id, string FullName, DateOnly BirthDate, DateOnly RegisteredAt);

