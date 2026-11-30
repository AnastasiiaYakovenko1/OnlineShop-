using FluentValidation;
using OrdersEf.Bll.DTOs;

namespace OrdersEf.Bll.Validation;
public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().MinimumLength(3).MaximumLength(30);
        RuleFor(x => x.CustomerId).GreaterThan(0);
    }
}
