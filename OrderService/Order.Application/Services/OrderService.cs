using Order.Application.DTOs;
using Order.Application.Interfaces;
using Order.Domain.Enums;
using OrderEntity = Order.Domain.Entities.Order;
using OrderItemEntity = Order.Domain.Entities.OrderItem;

namespace Order.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerClient _customerClient;
    private readonly IProductClient _productClient;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerClient customerClient,
        IProductClient productClient)
    {
        _orderRepository = orderRepository;
        _customerClient = customerClient;
        _productClient = productClient;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        if (request.CustomerId <= 0)
        {
            throw new Exception("Invalid customer id.");
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            throw new Exception("Order must contain at least one item.");
        }

        var customer = await _customerClient.GetCustomerByIdAsync(request.CustomerId);

        if (customer == null)
        {
            throw new Exception("Customer does not exist.");
        }

        var orderItems = new List<OrderItemEntity>();
        decimal totalAmount = 0;

        foreach (var item in request.Items)
        {
            if (item.ProductId <= 0)
            {
                throw new Exception("Invalid product id.");
            }

            if (item.Quantity <= 0)
            {
                throw new Exception("Quantity must be greater than zero.");
            }

            var product = await _productClient.GetProductByIdAsync(item.ProductId);

            if (product == null)
            {
                throw new Exception($"Product not found: {item.ProductId}");
            }

            if (product.StockQuantity < item.Quantity)
            {
                throw new Exception($"Stock not available for product: {product.Name}");
            }

            var orderItem = new OrderItemEntity
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * item.Quantity
            };

            orderItems.Add(orderItem);
            totalAmount += orderItem.TotalPrice;
        }

        var stockItems = request.Items.ToDictionary(
            x => x.ProductId,
            x => x.Quantity
        );

        var stockReserved = await _productClient.ReserveStockAsync(stockItems);

        if (!stockReserved)
        {
            throw new Exception("Stock reservation failed.");
        }

        var order = new OrderEntity
        {
            CustomerId = request.CustomerId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = OrderStatus.Confirmed,
            Items = orderItems
        };

        var createdOrder = await _orderRepository.AddAsync(order);

        return MapToResponse(createdOrder);
    }

    public async Task<OrderResponse?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
        {
            return null;
        }

        return MapToResponse(order);
    }

    public async Task<List<OrderResponse>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(MapToResponse).ToList();
    }

    private static OrderResponse MapToResponse(OrderEntity order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }
}