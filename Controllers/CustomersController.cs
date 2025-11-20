using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.Customers;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(IStoreCrudService crudService) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyCollection<CustomerDto>> GetCustomers(CancellationToken cancellationToken)
        => await crudService.GetCustomersAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int id, CancellationToken cancellationToken)
    {
        var customer = await crudService.GetCustomerAsync(id, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var created = await crudService.CreateCustomerAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCustomer), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(
        int id,
        [FromBody] UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await crudService.UpdateCustomerAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id, CancellationToken cancellationToken)
    {
        var removed = await crudService.DeleteCustomerAsync(id, cancellationToken);
        return removed ? NoContent() : NotFound();
    }
}

