using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using ProductionManagement.Data;

namespace ProductionManagement.Controllers.Api;

[ApiController]
[Route("api/calculate")]
public class CalculateApiController : ControllerBase
{
    private readonly ProductionDbContext _db;

    public CalculateApiController(ProductionDbContext db)
    {
        _db = db;
    }

    [HttpPost("production")]
    public IActionResult CalculateProduction(CalculateProductionRequest request)
    {
        var product = _db.Products.Find(request.ProductId);
        if (product is null || request.Quantity <= 0)
        {
            return NotFound();
        }

        var minutes = request.Quantity * product.ProductionTimePerUnit / Math.Max(request.EfficiencyFactor ?? 1.0f, 0.1f);
        return Ok(new
        {
            productId = product.Id,
            product = product.Name,
            request.Quantity,
            minutes,
            hours = Math.Round(minutes / 60.0, 2)
        });
    }

    public record CalculateProductionRequest(
        [property: JsonPropertyName("product_id")] int ProductId,
        int Quantity,
        [property: JsonPropertyName("efficiency_factor")] float? EfficiencyFactor);
}
