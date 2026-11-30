using System.ComponentModel.DataAnnotations;

namespace OrdersEf.Bll.DTOs;
public class CreateOrderDto
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string OrderNumber { get; set; } = "";
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }
}
