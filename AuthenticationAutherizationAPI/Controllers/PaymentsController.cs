using AuthenticationAutherizationAPI.DTOs.Common;
using AuthenticationAutherizationAPI.DTOs.Payments;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace AuthenticationAutherizationAPI.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/[controller]")]
[AllowAnonymous]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request)
    {
        try
        {
            var customer = await _paymentService.CreateCustomerAsync(request);
            return Ok(customer);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating customer");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] CreatePaymentProductRequest request)
    {
        try
        {
            var product = await _paymentService.CreateProductAsync(request);
            return Ok(product);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating product");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("prices")]
    public async Task<IActionResult> CreatePrice([FromBody] CreatePriceRequest request)
    {
        try
        {
            var price = await _paymentService.CreatePriceAsync(request);
            return Ok(price);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating price");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating price");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("payment-methods")]
    public async Task<IActionResult> AddPaymentMethod([FromBody] AttachPaymentMethodRequest request)
    {
        try
        {
            var paymentMethod = await _paymentService.CreatePaymentMethodAsync(request);
            return Ok(paymentMethod);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error adding payment method");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding payment method");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("create-intent")]
    public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequest request)
    {
        try
        {
            var paymentIntent = await _paymentService.CreatePaymentIntentAsync(request);
            return Ok(paymentIntent);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating payment intent");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating payment intent");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentRequest request)
    {
        try
        {
            var paymentIntent = await _paymentService.ConfirmPaymentIntentAsync(request.PaymentIntentId);
            return Ok(paymentIntent);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error confirming payment intent");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error confirming payment intent");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("status/{paymentIntentId}")]
    public async Task<IActionResult> GetStatus(string paymentIntentId)
    {
        try
        {
            var paymentIntent = await _paymentService.GetPaymentIntentStatusAsync(paymentIntentId);
            return Ok(paymentIntent);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error getting payment intent status");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment intent status");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("refund")]
    public async Task<IActionResult> Refund([FromBody] RefundPaymentRequest request)
    {
        try
        {
            var refund = await _paymentService.RefundPaymentAsync(request);
            return Ok(refund);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error issuing refund");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error issuing refund");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        try
        {
            IReadOnlyList<TransactionResponse> transactions = await _paymentService.GetTransactionsAsync();

            var response = new ApiResponse<IReadOnlyList<TransactionResponse>>
            {
                Success = true,
                Message = "Transactions retrieved successfully.",
                Data = transactions
            };

            return Ok(response);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error fetching transactions");
            return BadRequest(new { error = ex.StripeError?.Message ?? ex.Message, code = ex.StripeError?.Code });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions");
            return BadRequest(new { error = ex.Message });
        }
    }
}
