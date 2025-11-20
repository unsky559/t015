using WebApplication1.Dtos.Customers;
using WebApplication1.Dtos.Products;
using WebApplication1.Dtos.Purchases;

namespace WebApplication1.Services;

public interface IStoreCrudService
{
    // Customers
    Task<IReadOnlyCollection<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken);
    Task<CustomerDto?> GetCustomerAsync(int id, CancellationToken cancellationToken);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    Task<CustomerDto?> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteCustomerAsync(int id, CancellationToken cancellationToken);

    // Products
    Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(CancellationToken cancellationToken);
    Task<ProductDto?> GetProductAsync(int id, CancellationToken cancellationToken);
    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken);

    // Purchases
    Task<IReadOnlyCollection<PurchaseDto>> GetPurchasesAsync(CancellationToken cancellationToken);
    Task<PurchaseDto?> GetPurchaseAsync(int id, CancellationToken cancellationToken);
    Task<PurchaseDto> CreatePurchaseAsync(CreatePurchaseRequest request, CancellationToken cancellationToken);
    Task<PurchaseDto?> UpdatePurchaseAsync(int id, UpdatePurchaseRequest request, CancellationToken cancellationToken);
    Task<bool> DeletePurchaseAsync(int id, CancellationToken cancellationToken);
}

