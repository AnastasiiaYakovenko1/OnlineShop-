
namespace Orders.Bll.DTOs;

public class UpdateOrderStatusDto
{
    public string NewStatus { get; set; } = string.Empty;

    public string? Comment { get; set; }
}
