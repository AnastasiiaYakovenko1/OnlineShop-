namespace OrdersEf.Bll.DTOs;
public record OrderDto(int OrderId, string OrderNumber, int CustomerId, DateTime OrderDate, string Status, decimal TotalAmount);
