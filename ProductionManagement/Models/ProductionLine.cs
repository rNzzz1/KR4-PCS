namespace ProductionManagement.Models;

public class ProductionLine
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = "Stopped";

    public float EfficiencyFactor { get; set; } = 1.0f;

    public int? CurrentWorkOrderId { get; set; }

    public WorkOrder? CurrentWorkOrder { get; set; }

    public List<WorkOrder> WorkOrders { get; set; } = [];

    public bool IsAvailable => Status == "Active" && CurrentWorkOrderId is null;
}
