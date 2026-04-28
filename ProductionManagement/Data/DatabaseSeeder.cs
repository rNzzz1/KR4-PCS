using ProductionManagement.Models;

namespace ProductionManagement.Data;

public static class DatabaseSeeder
{
    public static void Initialize(ProductionDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Products.Any())
        {
            return;
        }

        var steel = new Material { Name = "Сталь листовая", Quantity = 1200, UnitOfMeasure = "кг", MinimalStock = 350 };
        var plastic = new Material { Name = "Пластик ABS", Quantity = 420, UnitOfMeasure = "кг", MinimalStock = 180 };
        var chips = new Material { Name = "Контроллеры", Quantity = 85, UnitOfMeasure = "шт", MinimalStock = 100 };
        var paint = new Material { Name = "Порошковая краска", Quantity = 95, UnitOfMeasure = "кг", MinimalStock = 70 };

        var pump = new Product
        {
            Name = "Насос промышленный",
            Description = "Компактный насос для производственных линий.",
            Specifications = "{\"power\":\"3.2 кВт\",\"pressure\":\"8 бар\"}",
            Category = "Оборудование",
            MinimalStock = 10,
            ProductionTimePerUnit = 45,
            ProductMaterials =
            [
                new ProductMaterial { Material = steel, QuantityNeeded = 12 },
                new ProductMaterial { Material = chips, QuantityNeeded = 1 },
                new ProductMaterial { Material = paint, QuantityNeeded = 0.4m }
            ]
        };

        var panel = new Product
        {
            Name = "Панель управления",
            Description = "Электронный модуль для автоматизации линии.",
            Specifications = "{\"voltage\":\"24 В\",\"ports\":\"8\"}",
            Category = "Электроника",
            MinimalStock = 25,
            ProductionTimePerUnit = 30,
            ProductMaterials =
            [
                new ProductMaterial { Material = plastic, QuantityNeeded = 1.2m },
                new ProductMaterial { Material = chips, QuantityNeeded = 2 }
            ]
        };

        var caseProduct = new Product
        {
            Name = "Защитный корпус",
            Description = "Металлический корпус для станочного оборудования.",
            Specifications = "{\"material\":\"сталь\",\"protection\":\"IP54\"}",
            Category = "Комплектующие",
            MinimalStock = 40,
            ProductionTimePerUnit = 18,
            ProductMaterials =
            [
                new ProductMaterial { Material = steel, QuantityNeeded = 4.5m },
                new ProductMaterial { Material = paint, QuantityNeeded = 0.25m }
            ]
        };

        var lineA = new ProductionLine { Name = "Линия A", Status = "Active", EfficiencyFactor = 1.2f };
        var lineB = new ProductionLine { Name = "Линия B", Status = "Stopped", EfficiencyFactor = 0.9f };
        var lineC = new ProductionLine { Name = "Линия C", Status = "Active", EfficiencyFactor = 1.0f };

        var order = new WorkOrder
        {
            Product = pump,
            ProductionLine = lineA,
            Quantity = 12,
            StartDate = DateTime.Today.AddHours(9),
            EstimatedEndDate = DateTime.Today.AddHours(16.5),
            Status = "InProgress",
            ProgressPercent = 35
        };

        db.AddRange(pump, panel, caseProduct, lineA, lineB, lineC, order);
        db.SaveChanges();

        lineA.CurrentWorkOrderId = order.Id;
        db.SaveChanges();
    }
}
