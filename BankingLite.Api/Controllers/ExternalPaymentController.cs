using BankingLite.Api.Interface;
using Microsoft.AspNetCore.Mvc;
using BankingLite.Api.Models.DTOs;

namespace BankingLite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalPaymentController : ControllerBase
    {
        private readonly IExternalPaymentRepo _repo;
        public ExternalPaymentController(IExternalPaymentRepo repo)
        {
            _repo = repo;
        }

        [HttpPost("payment")]
        public async Task<ActionResult<PaymentResponse>> ProcessPayment(PaymentRequest request)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            if (request.amount <= 0)
                return BadRequest("Amount must be greater than zero.");
            try
            {                
                var result = await _repo.ProcessPayment(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}