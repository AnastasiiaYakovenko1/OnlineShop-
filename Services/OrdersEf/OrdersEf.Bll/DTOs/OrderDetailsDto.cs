namespace OrdersEf.Bll.DTOs;
public record OrderDetailsDto(int OrderId, string OrderNumber, string CustomerName, string? RecipientName,
    string? DeliveryAddress, string? City, string Status, decimal TotalAmount,
    IReadOnlyList<OrderLineDto> Items);
public record OrderLineDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice);
