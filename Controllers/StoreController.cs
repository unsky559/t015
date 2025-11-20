using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoreController(IStoreReportService reportService) : ControllerBase
{
    [HttpGet("birthdays")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<BirthdayCustomerDto>>> GetBirthdayCustomers(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var customers = await reportService.GetBirthdayCustomersAsync(targetDate, cancellationToken);
        return Ok(customers);
    }

    [HttpGet("recent-buyers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyCollection<RecentBuyerDto>>> GetRecentBuyers(
        [FromQuery] int days = 7,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var buyers = await reportService.GetRecentBuyersAsync(days, cancellationToken);
            return Ok(buyers);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("customers/{customerId:int}/categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<CategoryStatDto>>> GetCustomerCategories(
        int customerId,
        CancellationToken cancellationToken)
    {
        try
        {
            var stats = await reportService.GetCustomerCategoryStatsAsync(customerId, cancellationToken);
            return Ok(stats);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

