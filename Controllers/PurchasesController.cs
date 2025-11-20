using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.Purchases;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController(IStoreCrudService crudService) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyCollection<PurchaseDto>> GetPurchases(CancellationToken cancellationToken)
        => await crudService.GetPurchasesAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseDto>> GetPurchase(int id, CancellationToken cancellationToken)
    {
        var purchase = await crudService.GetPurchaseAsync(id, cancellationToken);
        return purchase is null ? NotFound() : Ok(purchase);
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseDto>> CreatePurchase(
        [FromBody] CreatePurchaseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await crudService.CreatePurchaseAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetPurchase), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PurchaseDto>> UpdatePurchase(
        int id,
        [FromBody] UpdatePurchaseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await crudService.UpdatePurchaseAsync(id, request, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePurchase(int id, CancellationToken cancellationToken)
    {
        var removed = await crudService.DeletePurchaseAsync(id, cancellationToken);
        return removed ? NoContent() : NotFound();
    }
}

