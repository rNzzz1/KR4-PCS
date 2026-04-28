using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController : ControllerBase
{
    private readonly ProductionDbContext _db;

    public ProductsApiController(ProductionDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetProducts([FromQuery] string? category = null)
    {
        var query = _db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product => product.Category == category);
        }

        return Ok(query.OrderBy(product => product.Name).ToList());
    }

    [HttpGet("{id:int}/materials")]
    public IActionResult GetProductMaterials(int id)
    {
        var product = _db.Products
            .Include(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product.ProductMaterials.Select(item => new
        {
            item.MaterialId,
            material = item.Material?.Name,
            item.QuantityNeeded,
            unit = item.Material?.UnitOfMeasure
        }));
    }

    [HttpPost]
    public IActionResult CreateProduct(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            ProductionTimePerUnit = request.ProductionTime,
            Category = request.Category,
            Description = request.Description ?? string.Empty,
            Specifications = request.Specifications ?? "{}",
            MinimalStock = request.MinimalStock
        };

        _db.Products.Add(product);
        _db.SaveChanges();
        return Created($"/api/products/{product.Id}", product);
    }

    public record CreateProductRequest(
        string Name,
        [property: JsonPropertyName("prod_time")] int ProductionTime,
        string Category,
        string? Description,
        string? Specifications,
        [property: JsonPropertyName("minimal_stock")] int MinimalStock);
}
