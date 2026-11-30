using OrdersEf.Domain.Exceptions;

namespace OrdersEf.Domain.Entities;

public class OrderDetails
{
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public string RecipientName { get; private set; } = "";
    public string DeliveryAddress { get; private set; } = "";
    public string City { get; private set; } = "";
    public string DeliveryMethod { get; private set; } = "";
    public string? PostalCode { get; private set; }
    public string? CustomerComment { get; private set; }

    private OrderDetails() { }
    public OrderDetails(string recipientName, string deliveryAddress, string city, string deliveryMethod)
    {
        if (string.IsNullOrWhiteSpace(recipientName) || string.IsNullOrWhiteSpace(deliveryAddress) ||
            string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(deliveryMethod))
            throw new DomainException("Recipient, address, city and delivery method are required.");
        RecipientName = recipientName.Trim();
        DeliveryAddress = deliveryAddress.Trim();
        City = city.Trim();
        DeliveryMethod = deliveryMethod.Trim();
    }
}
