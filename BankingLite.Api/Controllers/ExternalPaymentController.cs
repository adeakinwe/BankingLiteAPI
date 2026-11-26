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
                return Ok(new { Success = false, Message = ex.Message, Reference = "" });
            }
            catch (ArgumentException ex)
            {
                return Ok(new { Success = false, Message = ex.Message, Reference = "" });
            }
            catch (Exception ex)
            {
                if (ex is HttpRequestException httpException)
                {
                    if (httpException.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                        return StatusCode(503, "Service Unavailable");
                }
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("transaction-status/{idempotencyKey}")]
        public async Task<ActionResult<PaymentStatus>> PaymentTransactionStatus(string idempotencyKey)
        {
            try
            {
                var result = await _repo.PaymentTransactionStatus(idempotencyKey);
                if (result != null)
                {
                    return Ok(result); 
                }
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Ok(new { Success = false, Message = ex.Message, Reference = "" });
            }
            catch (ArgumentException ex)
            {
                return Ok(new { Success = false, Message = ex.Message, Reference = "" });
            }
            catch (Exception ex)
            {
                if (ex is HttpRequestException httpException)
                {
                    if (httpException.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                        return StatusCode(503, "Service Unavailable");
                }
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}