namespace Product.Application.DTOs;

public class ReserveStockRequest
{
    public List<ReserveStockItemRequest> Items { get; set; } = new();
}