using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;

namespace ProductionManagement.Controllers.Api;

[ApiController]
[Route("api/lines")]
public class LinesApiController : ControllerBase
{
    private readonly ProductionDbContext _db;

    public LinesApiController(ProductionDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetLines([FromQuery] bool available = false)
    {
        var query = _db.ProductionLines
            .Include(line => line.CurrentWorkOrder)
            .ThenInclude(order => order!.Product)
            .AsNoTracking();

        if (available)
        {
            query = query.Where(line => line.Status == "Active" && line.CurrentWorkOrderId == null);
        }

        return Ok(query.OrderBy(line => line.Name).ToList());
    }

    [HttpPut("{id:int}/status")]
    public IActionResult UpdateStatus(int id, UpdateLineStatusRequest request)
    {
        var line = _db.ProductionLines.Find(id);
        if (line is null)
        {
            return NotFound();
        }

        line.Status = request.Status == "Active" ? "Active" : "Stopped";
        if (line.Status == "Stopped")
        {
            line.CurrentWorkOrderId = null;
        }

        _db.SaveChanges();
        return Ok(line);
    }

    [HttpGet("{id:int}/schedule")]
    public IActionResult GetSchedule(int id)
    {
        var line = _db.ProductionLines
            .Include(item => item.WorkOrders.OrderBy(order => order.StartDate))
            .ThenInclude(order => order.Product)
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);

        if (line is null)
        {
            return NotFound();
        }

        return Ok(line.WorkOrders.Select(order => new
        {
            order.Id,
            product = order.Product?.Name,
            order.Quantity,
            order.Status,
            order.StartDate,
            order.EstimatedEndDate
        }));
    }

    public record UpdateLineStatusRequest(string Status);
}
