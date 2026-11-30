
namespace Orders.Domain.Entities;

public class OrderDetails
{
    public int OrderId { get; set; }

    public string RecipientName { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string? PostalCode { get; set; }

    public string DeliveryMethod { get; set; } = string.Empty;

    public string? CustomerComment { get; set; }
}
