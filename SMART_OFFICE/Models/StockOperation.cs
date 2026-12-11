namespace SmartOffice.Models;

// ДЕНЬ 9. БИЗНЕС-ЛОГИКА: типизированная запись журнала складских операций.
public sealed class StockOperation
{
    public StockOperation(DateTimeOffset occurredAt, string operation, string productId, string productName, int quantity, string details)
    {
        OccurredAt = occurredAt;
        Operation = operation;
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        Details = details;
    }

    public DateTimeOffset OccurredAt { get; }
    public string Operation { get; }
    public string ProductId { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public string Details { get; }
}
