using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;
using ProductionManagement.ViewModels;

namespace ProductionManagement.Controllers;

public class DashboardController : Controller
{
    private readonly ProductionDbContext _db;

    public DashboardController(ProductionDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(string? category, string? search, string? orderStatus, bool lowStock = false)
    {
        var productsQuery = _db.Products
            .Include(product => product.ProductMaterials)
            .ThenInclude(productMaterial => productMaterial.Material)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(category))
        {
            productsQuery = productsQuery.Where(product => product.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            productsQuery = productsQuery.Where(product => product.Name.Contains(search));
        }

        var ordersQuery = _db.WorkOrders
            .Include(order => order.Product)
            .Include(order => order.ProductionLine)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(orderStatus))
        {
            ordersQuery = ordersQuery.Where(order => order.Status == orderStatus);
        }

        var materialsQuery = _db.Materials.AsNoTracking();
        if (lowStock)
        {
            materialsQuery = materialsQuery.Where(material => material.Quantity <= material.MinimalStock);
        }

        var model = new DashboardViewModel
        {
            Materials = materialsQuery.OrderBy(material => material.Name).ToList(),
            Products = productsQuery.OrderBy(product => product.Name).ToList(),
            Lines = _db.ProductionLines
                .Include(line => line.CurrentWorkOrder)
                .ThenInclude(order => order!.Product)
                .Include(line => line.WorkOrders.OrderBy(order => order.StartDate))
                .ThenInclude(order => order.Product)
                .AsNoTracking()
                .OrderBy(line => line.Name)
                .ToList(),
            Orders = ordersQuery.OrderByDescending(order => order.StartDate).ToList(),
            CategoryFilter = category,
            ProductSearch = search,
            OrderStatusFilter = orderStatus,
            LowStockOnly = lowStock
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult AddMaterial(string name, decimal quantity, string unit, decimal minStock)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _db.Materials.Add(new Material
            {
                Name = name.Trim(),
                Quantity = quantity,
                UnitOfMeasure = unit.Trim(),
                MinimalStock = minStock
            });
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult ReplenishMaterial(int id, decimal amount)
    {
        var material = _db.Materials.Find(id);
        if (material is not null)
        {
            material.Quantity += amount;
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult CreateProduct(
        string name,
        string description,
        string specifications,
        string category,
        int minimalStock,
        int productionTimePerUnit,
        int[] materialIds,
        decimal[] quantityNeeded)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return RedirectToAction(nameof(Index));
        }

        var product = new Product
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Specifications = string.IsNullOrWhiteSpace(specifications) ? "{}" : specifications.Trim(),
            Category = category?.Trim() ?? string.Empty,
            MinimalStock = minimalStock,
            ProductionTimePerUnit = productionTimePerUnit
        };

        for (var i = 0; i < materialIds.Length && i < quantityNeeded.Length; i++)
        {
            if (quantityNeeded[i] > 0)
            {
                product.ProductMaterials.Add(new ProductMaterial
                {
                    MaterialId = materialIds[i],
                    QuantityNeeded = quantityNeeded[i]
                });
            }
        }

        _db.Products.Add(product);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult CreateOrder(int productId, int quantity, int? lineId, DateTime? startDate)
    {
        var product = _db.Products
            .Include(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .FirstOrDefault(item => item.Id == productId);

        if (product is null || quantity <= 0)
        {
            return RedirectToAction(nameof(Index));
        }

        var shortage = GetMaterialShortage(product, quantity);
        if (shortage.Count > 0)
        {
            TempData["Error"] = "Недостаточно материалов: " + string.Join(", ", shortage);
            return RedirectToAction(nameof(Index));
        }

        ProductionLine? line = null;
        if (lineId.HasValue)
        {
            line = _db.ProductionLines.FirstOrDefault(item => item.Id == lineId.Value);
        }

        var start = startDate ?? DateTime.Now;
        var minutes = CalculateProductionMinutes(product.ProductionTimePerUnit, quantity, line?.EfficiencyFactor ?? 1.0f);

        ReserveMaterials(product, quantity);

        _db.WorkOrders.Add(new WorkOrder
        {
            ProductId = product.Id,
            ProductionLineId = line?.Id,
            Quantity = quantity,
            StartDate = start,
            EstimatedEndDate = start.AddMinutes(minutes),
            Status = "Pending",
            ProgressPercent = 0
        });

        _db.SaveChanges();
        TempData["Success"] = "Заказ создан, материалы зарезервированы.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult StartOrder(int id)
    {
        var order = _db.WorkOrders.Include(item => item.ProductionLine).FirstOrDefault(item => item.Id == id);
        if (order is null || order.Status is "Completed" or "Cancelled")
        {
            return RedirectToAction(nameof(Index));
        }

        var line = order.ProductionLine;
        if (line is null)
        {
            line = _db.ProductionLines.FirstOrDefault(item => item.Status == "Active" && item.CurrentWorkOrderId == null);
            order.ProductionLineId = line?.Id;
        }

        if (line is null || line.Status != "Active" || line.CurrentWorkOrderId is not null)
        {
            TempData["Error"] = "Нет доступной активной линии для запуска заказа.";
            return RedirectToAction(nameof(Index));
        }

        order.Status = "InProgress";
        order.ProgressPercent = Math.Max(order.ProgressPercent, 1);
        line.CurrentWorkOrderId = order.Id;
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult CancelOrder(int id)
    {
        var order = _db.WorkOrders.FirstOrDefault(item => item.Id == id);
        if (order is not null)
        {
            order.Status = "Cancelled";
            order.ProgressPercent = 0;
            var line = _db.ProductionLines.FirstOrDefault(item => item.CurrentWorkOrderId == order.Id);
            if (line is not null)
            {
                line.CurrentWorkOrderId = null;
            }
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult ChangeOrderDate(int id, DateTime startDate)
    {
        var order = _db.WorkOrders
            .Include(item => item.Product)
            .Include(item => item.ProductionLine)
            .FirstOrDefault(item => item.Id == id);

        if (order?.Product is not null)
        {
            order.StartDate = startDate;
            var minutes = CalculateProductionMinutes(
                order.Product.ProductionTimePerUnit,
                order.Quantity,
                order.ProductionLine?.EfficiencyFactor ?? 1.0f);
            order.EstimatedEndDate = startDate.AddMinutes(minutes);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult SetLineStatus(int id, string status)
    {
        var line = _db.ProductionLines.Find(id);
        if (line is not null)
        {
            line.Status = status == "Active" ? "Active" : "Stopped";
            if (line.Status == "Stopped")
            {
                line.CurrentWorkOrderId = null;
            }
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult SetLineEfficiency(int id, float efficiencyFactor)
    {
        var line = _db.ProductionLines.Find(id);
        if (line is not null)
        {
            line.EfficiencyFactor = Math.Clamp(efficiencyFactor, 0.5f, 2.0f);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult AssignOrderToLine(int lineId, int orderId)
    {
        var line = _db.ProductionLines.Find(lineId);
        var order = _db.WorkOrders.Find(orderId);
        if (line is not null && order is not null && line.Status == "Active")
        {
            order.ProductionLineId = line.Id;
            order.Status = "InProgress";
            order.ProgressPercent = Math.Max(order.ProgressPercent, 1);
            line.CurrentWorkOrderId = order.Id;
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    private static double CalculateProductionMinutes(int productionTimePerUnit, int quantity, float efficiencyFactor)
    {
        return quantity * productionTimePerUnit / Math.Max(efficiencyFactor, 0.1f);
    }

    private static List<string> GetMaterialShortage(Product product, int quantity)
    {
        return product.ProductMaterials
            .Where(item => item.Material is not null && item.Material.Quantity < item.QuantityNeeded * quantity)
            .Select(item => $"{item.Material!.Name} нужно {item.QuantityNeeded * quantity:0.###} {item.Material.UnitOfMeasure}")
            .ToList();
    }

    private static void ReserveMaterials(Product product, int quantity)
    {
        foreach (var item in product.ProductMaterials)
        {
            if (item.Material is not null)
            {
                item.Material.Quantity -= item.QuantityNeeded * quantity;
            }
        }
    }
}
