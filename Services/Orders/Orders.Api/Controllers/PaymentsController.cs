
using Microsoft.AspNetCore.Mvc;
using Orders.Bll.DTOs;
using Orders.Bll.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("order/{orderId:int}")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaymentDto>> GetByOrderId(
        int orderId,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetPaymentByOrderIdAsync(
            orderId, cancellationToken);

        if (payment is null)
            return NotFound();

        return Ok(payment);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentDto>> Create(
        [FromBody] CreatePaymentDto dto,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentService.RegisterPaymentAsync(
            dto, cancellationToken);

        return CreatedAtAction(
            nameof(GetByOrderId),
            new { orderId = payment.OrderId },
            payment);
    }
}
