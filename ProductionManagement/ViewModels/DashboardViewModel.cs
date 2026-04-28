using ProductionManagement.Models;

namespace ProductionManagement.ViewModels;

public class DashboardViewModel
{
    public List<Material> Materials { get; set; } = [];
    public List<Product> Products { get; set; } = [];
    public List<ProductionLine> Lines { get; set; } = [];
    public List<WorkOrder> Orders { get; set; } = [];
    public string? CategoryFilter { get; set; }
    public string? ProductSearch { get; set; }
    public string? OrderStatusFilter { get; set; }
    public bool LowStockOnly { get; set; }

    public List<string> Categories => Products
        .Select(product => product.Category)
        .Where(category => !string.IsNullOrWhiteSpace(category))
        .Distinct()
        .Order()
        .ToList();
}
