using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api;

[ApiController]
[Route("api/orders")]
public class OrdersApiController : ControllerBase
{
    private readonly ProductionDbContext _db;

    public OrdersApiController(ProductionDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetOrders([FromQuery] string? status = null, [FromQuery] string? date = null)
    {
        var query = _db.WorkOrders
            .Include(order => order.Product)
            .Include(order => order.ProductionLine)
            .AsNoTracking();

        if (status == "active")
        {
            query = query.Where(order => order.Status == "Pending" || order.Status == "InProgress");
        }
        else if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(order => order.Status == status);
        }

        if (date == "today")
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            query = query.Where(order => order.StartDate >= today && order.StartDate < tomorrow);
        }

        return Ok(query.OrderByDescending(order => order.StartDate).ToList());
    }

    [HttpPost]
    public IActionResult CreateOrder(CreateOrderRequest request)
    {
        var product = _db.Products
            .Include(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .FirstOrDefault(item => item.Id == request.ProductId);

        if (product is null || request.Quantity <= 0)
        {
            return BadRequest("Некорректный продукт или количество.");
        }

        var shortage = product.ProductMaterials
            .Where(item => item.Material is not null && item.Material.Quantity < item.QuantityNeeded * request.Quantity)
            .Select(item => item.Material!.Name)
            .ToList();

        if (shortage.Count > 0)
        {
            return BadRequest(new { message = "Недостаточно материалов", shortage });
        }

        var line = request.LineId.HasValue
            ? _db.ProductionLines.FirstOrDefault(item => item.Id == request.LineId)
            : null;
        var start = DateTime.Now;
        var minutes = request.Quantity * product.ProductionTimePerUnit / Math.Max(line?.EfficiencyFactor ?? 1.0f, 0.1f);

        foreach (var item in product.ProductMaterials)
        {
            if (item.Material is not null)
            {
                item.Material.Quantity -= item.QuantityNeeded * request.Quantity;
            }
        }

        var order = new WorkOrder
        {
            ProductId = product.Id,
            ProductionLineId = line?.Id,
            Quantity = request.Quantity,
            StartDate = start,
            EstimatedEndDate = start.AddMinutes(minutes),
            Status = "Pending"
        };

        _db.WorkOrders.Add(order);
        _db.SaveChanges();
        return Created($"/api/orders/{order.Id}/details", order);
    }

    [HttpPut("{id:int}/progress")]
    public IActionResult UpdateProgress(int id, UpdateProgressRequest request)
    {
        var order = _db.WorkOrders.Find(id);
        if (order is null)
        {
            return NotFound();
        }

        order.ProgressPercent = Math.Clamp(request.Percent, 0, 100);
        order.Status = order.ProgressPercent >= 100 ? "Completed" : "InProgress";

        if (order.Status == "Completed")
        {
            var line = _db.ProductionLines.FirstOrDefault(item => item.CurrentWorkOrderId == order.Id);
            if (line is not null)
            {
                line.CurrentWorkOrderId = null;
            }
        }

        _db.SaveChanges();
        return Ok(order);
    }

    [HttpGet("{id:int}/details")]
    public IActionResult GetDetails(int id)
    {
        var order = _db.WorkOrders
            .Include(item => item.Product)
            .ThenInclude(product => product!.ProductMaterials)
            .ThenInclude(productMaterial => productMaterial.Material)
            .Include(item => item.ProductionLine)
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);

        return order is null ? NotFound() : Ok(order);
    }

    public record CreateOrderRequest(
        [property: JsonPropertyName("product_id")] int ProductId,
        int Quantity,
        [property: JsonPropertyName("line_id")] int? LineId);

    public record UpdateProgressRequest(int Percent);
}
