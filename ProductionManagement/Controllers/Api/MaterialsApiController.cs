using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api;

[ApiController]
[Route("api/materials")]
public class MaterialsApiController : ControllerBase
{
    private readonly ProductionDbContext _db;

    public MaterialsApiController(ProductionDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetMaterials([FromQuery(Name = "low_stock")] bool lowStock = false)
    {
        var query = _db.Materials.AsNoTracking();
        if (lowStock)
        {
            query = query.Where(material => material.Quantity <= material.MinimalStock);
        }

        return Ok(query.OrderBy(material => material.Name).ToList());
    }

    [HttpPost]
    public IActionResult CreateMaterial(CreateMaterialRequest request)
    {
        var material = new Material
        {
            Name = request.Name,
            Quantity = request.Quantity,
            UnitOfMeasure = request.Unit,
            MinimalStock = request.MinimalStock
        };

        _db.Materials.Add(material);
        _db.SaveChanges();
        return Created($"/api/materials/{material.Id}", material);
    }

    [HttpPut("{id:int}/stock")]
    public IActionResult UpdateStock(int id, UpdateStockRequest request)
    {
        var material = _db.Materials.Find(id);
        if (material is null)
        {
            return NotFound();
        }

        material.Quantity += request.Amount;
        _db.SaveChanges();
        return Ok(material);
    }

    public record CreateMaterialRequest(
        string Name,
        decimal Quantity,
        string Unit,
        [property: JsonPropertyName("min_stock")] decimal MinimalStock);

    public record UpdateStockRequest(decimal Amount);
}
