namespace Product.Application.DTOs;

public class ReserveStockItemRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}