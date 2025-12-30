using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Commands.ProcessPayment;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id}/process")]
    public async Task<IActionResult> ProcessPayment(Guid id)
    {
        var command = new ProcessPaymentCommand(id);
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
