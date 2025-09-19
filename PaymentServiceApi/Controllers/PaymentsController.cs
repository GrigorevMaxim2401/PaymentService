using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.DataAccess.Models;
using PaymentServiceApi.UseCases;

namespace PaymentServiceApi.Controllers
{
    [ApiController]
    [Route("payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Payment>> UpdateStatus([FromBody] UpdatePaymentStatusCommand command)
        {
            var payment = await _mediator.Send(command);
            return Ok(payment);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> Get(int id)
        {
            var payment = await _mediator.Send(new UpdatePaymentStatusCommand(id, ""));
            if (payment == null)
                return NotFound();

            return Ok(payment);
        }
    }
}
