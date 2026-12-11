namespace SmartOffice.Models;

// ДЕНЬ 12. ИНТЕГРАЦИЯ: неизменяемая сводка для главной панели.
public sealed class DashboardSummary
{
    public DashboardSummary(int productCount, int lowStockCount, int totalUnits, decimal inventoryValue, int operationCount)
    {
        ProductCount = productCount;
        LowStockCount = lowStockCount;
        TotalUnits = totalUnits;
        InventoryValue = inventoryValue;
        OperationCount = operationCount;
    }

    public int ProductCount { get; }
    public int LowStockCount { get; }
    public int TotalUnits { get; }
    public decimal InventoryValue { get; }
    public int OperationCount { get; }
}
