using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.Customers;
using WebApplication1.Dtos.Products;
using WebApplication1.Dtos.Purchases;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class StoreCrudService(StoreDbContext dbContext) : IStoreCrudService
{
    #region Customers

    public async Task<IReadOnlyCollection<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => MapCustomer(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerDto?> GetCustomerAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return customer is null ? null : MapCustomer(customer);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            FullName = request.FullName,
            BirthDate = request.BirthDate,
            RegisteredAt = request.RegisteredAt
        };

        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapCustomer(customer);
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        customer.FullName = request.FullName;
        customer.BirthDate = request.BirthDate;
        customer.RegisteredAt = request.RegisteredAt;

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapCustomer(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (customer is null)
        {
            return false;
        }

        dbContext.Customers.Remove(customer);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion

    #region Products

    public async Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => MapProduct(p))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductDto?> GetProductAsync(int id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product is null ? null : MapProduct(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Category = request.Category,
            Sku = request.Sku,
            Price = request.Price
        };

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapProduct(product);
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        product.Name = request.Name;
        product.Category = request.Category;
        product.Sku = request.Sku;
        product.Price = request.Price;

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapProduct(product);
    }

    public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion

    #region Purchases

    public async Task<IReadOnlyCollection<PurchaseDto>> GetPurchasesAsync(CancellationToken cancellationToken)
    {
        var purchases = await dbContext.Purchases
            .AsNoTracking()
            .Include(p => p.Customer)
            .Include(p => p.Items)
                .ThenInclude(i => i.Product)
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync(cancellationToken);

        return purchases.Select(MapPurchase).ToList();
    }

    public async Task<PurchaseDto?> GetPurchaseAsync(int id, CancellationToken cancellationToken)
    {
        var purchase = await dbContext.Purchases
            .AsNoTracking()
            .Include(p => p.Customer)
            .Include(p => p.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return purchase is null ? null : MapPurchase(purchase);
    }

    public async Task<PurchaseDto> CreatePurchaseAsync(CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);

        var products = await LoadProductsAsync(request.Items, cancellationToken);

        var purchase = new Purchase
        {
            Number = request.Number,
            PurchasedAt = request.PurchasedAt,
            CustomerId = request.CustomerId,
            Items = CreatePurchaseItems(request.Items, products)
        };
        purchase.TotalAmount = purchase.Items.Sum(i => i.LineTotal);

        dbContext.Purchases.Add(purchase);
        await dbContext.SaveChangesAsync(cancellationToken);

        await dbContext.Entry(purchase).Reference(p => p.Customer).LoadAsync(cancellationToken);
        await dbContext.Entry(purchase).Collection(p => p.Items).Query().Include(i => i.Product).LoadAsync(cancellationToken);

        return MapPurchase(purchase);
    }

    public async Task<PurchaseDto?> UpdatePurchaseAsync(int id, UpdatePurchaseRequest request, CancellationToken cancellationToken)
    {
        var purchase = await dbContext.Purchases
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (purchase is null)
        {
            return null;
        }

        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);
        var products = await LoadProductsAsync(request.Items, cancellationToken);

        purchase.Number = request.Number;
        purchase.PurchasedAt = request.PurchasedAt;
        purchase.CustomerId = request.CustomerId;

        dbContext.PurchaseItems.RemoveRange(purchase.Items);
        purchase.Items = CreatePurchaseItems(request.Items, products);
        purchase.TotalAmount = purchase.Items.Sum(i => i.LineTotal);

        await dbContext.SaveChangesAsync(cancellationToken);

        await dbContext.Entry(purchase).Reference(p => p.Customer).LoadAsync(cancellationToken);
        await dbContext.Entry(purchase).Collection(p => p.Items).Query().Include(i => i.Product).LoadAsync(cancellationToken);

        return MapPurchase(purchase);
    }

    public async Task<bool> DeletePurchaseAsync(int id, CancellationToken cancellationToken)
    {
        var purchase = await dbContext.Purchases.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (purchase is null)
        {
            return false;
        }

        dbContext.Purchases.Remove(purchase);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion

    #region Helpers

    private static CustomerDto MapCustomer(Customer customer) =>
        new(customer.Id, customer.FullName, customer.BirthDate, customer.RegisteredAt);

    private static ProductDto MapProduct(Product product) =>
        new(product.Id, product.Name, product.Category, product.Sku, product.Price);

    private static PurchaseDto MapPurchase(Purchase purchase) =>
        new(
            purchase.Id,
            purchase.Number,
            purchase.PurchasedAt,
            purchase.TotalAmount,
            purchase.CustomerId,
            purchase.Customer.FullName,
            purchase.Items
                .Select(i => new PurchaseItemDto(
                    i.ProductId,
                    i.Product.Name,
                    i.Product.Category,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal))
                .ToList());

    private async Task EnsureCustomerExistsAsync(int customerId, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Customers.AnyAsync(c => c.Id == customerId, cancellationToken);
        if (!exists)
        {
            throw new InvalidOperationException($"Клієнта з id={customerId} не знайдено.");
        }
    }

    private async Task<Dictionary<int, Product>> LoadProductsAsync(IEnumerable<PurchaseItemRequest> items, CancellationToken cancellationToken)
    {
        var productIds = items.Select(i => i.ProductId).Distinct().ToList();
        var products = await dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            var missing = productIds.Where(id => !products.ContainsKey(id));
            throw new InvalidOperationException($"Не знайдено продукти з ідентифікаторами: {string.Join(", ", missing)}");
        }

        return products;
    }

    private static List<PurchaseItem> CreatePurchaseItems(IEnumerable<PurchaseItemRequest> items, Dictionary<int, Product> products)
    {
        return items.Select(item =>
        {
            var product = products[item.ProductId];
            var price = item.UnitPrice ?? product.Price;
            return new PurchaseItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = price
            };
        }).ToList();
    }

    #endregion
}

