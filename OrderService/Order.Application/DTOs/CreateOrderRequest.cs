namespace Order.Application.DTOs;

public class CreateOrderRequest
{
    public int CustomerId{get;set;}
    public List<CreateOrderItemRequest> Items {get;set;} = new();
}
