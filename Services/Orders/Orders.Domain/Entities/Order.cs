
namespace Orders.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public int? PromotionId { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = "New";

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public byte[]? RowVersion { get; set; }
}
