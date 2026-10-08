using AuthenticationAutherizationAPI.Configuration;
using AuthenticationAutherizationAPI.DTOs.Payments;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Stripe;

namespace AuthenticationAutherizationAPI.Services.Implementations;

public class StripePaymentService : IPaymentService
{
    private readonly StripeSettings _settings;
    private readonly ILogger<StripePaymentService> _logger;

    public StripePaymentService(IOptions<StripeSettings> options, ILogger<StripePaymentService> logger)
    {
        _settings = options.Value;
        _logger = logger;

        StripeConfiguration.ApiKey = _settings.SecretKey;
    }

    public async Task<PaymentCustomerResponse> CreateCustomerAsync(CreateCustomerRequest request)
    {
        var options = new CustomerCreateOptions
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone
        };

        var service = new CustomerService();
        var customer = await service.CreateAsync(options);

        return new PaymentCustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name ?? string.Empty,
            Email = customer.Email ?? string.Empty,
            Phone = customer.Phone ?? string.Empty,
            Created = customer.Created,
            DefaultPaymentMethodId = customer.InvoiceSettings?.DefaultPaymentMethodId
        };
    }

    public async Task<PaymentProductResponse> CreateProductAsync(CreatePaymentProductRequest request)
    {
        var options = new ProductCreateOptions
        {
            Name = request.Name,
            Description = request.Description
        };

        var service = new Stripe.ProductService();
        var product = await service.CreateAsync(options);

        return new PaymentProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description ?? string.Empty,
            Active = product.Active,
            Created = product.Created
        };
    }

    public async Task<PaymentPriceResponse> CreatePriceAsync(CreatePriceRequest request)
    {
        var currency = string.IsNullOrWhiteSpace(request.Currency) ? _settings.Currency : request.Currency;

        var options = new PriceCreateOptions
        {
            Product = request.ProductId,
            Currency = currency,
            UnitAmount = (long)(request.Amount * 100)
        };

        var service = new PriceService();
        var price = await service.CreateAsync(options);

        return new PaymentPriceResponse
        {
            Id = price.Id,
            ProductId = price.ProductId,
            UnitAmount = price.UnitAmount.HasValue ? price.UnitAmount.Value / 100M : request.Amount,
            Currency = price.Currency.ToUpper(),
            Active = price.Active
        };
    }

    public async Task<PaymentMethodResponse> CreatePaymentMethodAsync(AttachPaymentMethodRequest request)
    {
        var tokenService = new Stripe.TokenService();
        var token = await tokenService.GetAsync(request.Token);

        if (token.Type != "card")
        {
            throw new InvalidOperationException("The supplied token is not a card token.");
        }

        var paymentMethodService = new PaymentMethodService();
        var paymentMethod = await paymentMethodService.CreateAsync(new PaymentMethodCreateOptions
        {
            Type = "card",
            Card = new PaymentMethodCardOptions
            {
                Token = request.Token
            }
        });

        await paymentMethodService.AttachAsync(paymentMethod.Id, new PaymentMethodAttachOptions
        {
            Customer = request.CustomerId
        });

        var customerService = new CustomerService();
        await customerService.UpdateAsync(request.CustomerId, new CustomerUpdateOptions
        {
            InvoiceSettings = new CustomerInvoiceSettingsOptions
            {
                DefaultPaymentMethod = paymentMethod.Id
            }
        });

        return new PaymentMethodResponse
        {
            Id = paymentMethod.Id,
            CustomerId = request.CustomerId,
            Type = paymentMethod.Type,
            CardBrand = paymentMethod.Card?.Brand ?? string.Empty,
            CardLast4 = paymentMethod.Card?.Last4 ?? string.Empty
        };
    }

    public async Task<PaymentIntentResponse> CreatePaymentIntentAsync(CreatePaymentIntentRequest request)
    {
        var customerService = new CustomerService();
        var customer = await customerService.GetAsync(request.CustomerId);

        if (string.IsNullOrWhiteSpace(customer.InvoiceSettings?.DefaultPaymentMethodId))
        {
            throw new InvalidOperationException("Customer has no default payment method. Please attach a payment method first.");
        }

        var currency = string.IsNullOrWhiteSpace(request.Currency) ? _settings.Currency : request.Currency;

        var options = new PaymentIntentCreateOptions
        {
            Amount = (long)(request.Amount * 100),
            Currency = currency,
            Customer = request.CustomerId,
            PaymentMethod = customer.InvoiceSettings.DefaultPaymentMethodId,
            Description = request.Description,
            ConfirmationMethod = "manual",
            Confirm = false,
            PaymentMethodTypes = new List<string> { "card" }
        };

        var paymentIntentService = new PaymentIntentService();
        var paymentIntent = await paymentIntentService.CreateAsync(options);

        return new PaymentIntentResponse
        {
            Id = paymentIntent.Id,
            Amount = paymentIntent.Amount / 100M,
            Currency = paymentIntent.Currency.ToUpper(),
            Status = paymentIntent.Status,
            CustomerId = paymentIntent.CustomerId ?? request.CustomerId,
            PaymentMethodId = paymentIntent.PaymentMethodId,
            ClientSecret = paymentIntent.ClientSecret,
            Description = paymentIntent.Description,
            LatestChargeId = paymentIntent.LatestChargeId
        };
    }

    public async Task<PaymentIntentResponse> ConfirmPaymentIntentAsync(string paymentIntentId)
    {
        var paymentIntentService = new PaymentIntentService();
        var paymentIntent = await paymentIntentService.ConfirmAsync(paymentIntentId, new PaymentIntentConfirmOptions());

        return new PaymentIntentResponse
        {
            Id = paymentIntent.Id,
            Amount = paymentIntent.Amount / 100M,
            Currency = paymentIntent.Currency.ToUpper(),
            Status = paymentIntent.Status,
            CustomerId = paymentIntent.CustomerId ?? string.Empty,
            PaymentMethodId = paymentIntent.PaymentMethodId,
            ClientSecret = paymentIntent.ClientSecret,
            Description = paymentIntent.Description,
            LatestChargeId = paymentIntent.LatestChargeId
        };
    }

    public async Task<PaymentIntentResponse> GetPaymentIntentStatusAsync(string paymentIntentId)
    {
        var paymentIntentService = new PaymentIntentService();
        var paymentIntent = await paymentIntentService.GetAsync(paymentIntentId);

        return new PaymentIntentResponse
        {
            Id = paymentIntent.Id,
            Amount = paymentIntent.Amount / 100M,
            Currency = paymentIntent.Currency.ToUpper(),
            Status = paymentIntent.Status,
            CustomerId = paymentIntent.CustomerId ?? string.Empty,
            PaymentMethodId = paymentIntent.PaymentMethodId,
            ClientSecret = paymentIntent.ClientSecret,
            Description = paymentIntent.Description,
            LatestChargeId = paymentIntent.LatestChargeId
        };
    }

    public async Task<PaymentRefundResponse> RefundPaymentAsync(RefundPaymentRequest request)
    {
        var paymentIntentService = new PaymentIntentService();
        var paymentIntent = await paymentIntentService.GetAsync(request.PaymentIntentId);

        if (string.IsNullOrWhiteSpace(paymentIntent.LatestChargeId))
        {
            throw new InvalidOperationException("No charge found for this Payment Intent to refund.");
        }

        var refundOptions = new RefundCreateOptions
        {
            Charge = paymentIntent.LatestChargeId,
            Reason = request.Reason
        };

        if (request.Amount.HasValue && request.Amount.Value > 0)
        {
            refundOptions.Amount = (long)(request.Amount.Value * 100);
        }

        var refundService = new RefundService();
        var refund = await refundService.CreateAsync(refundOptions);

        return new PaymentRefundResponse
        {
            Id = refund.Id,
            PaymentIntentId = request.PaymentIntentId,
            ChargeId = refund.ChargeId,
            Amount = refund.Amount / 100M,
            Currency = refund.Currency.ToUpper(),
            Status = refund.Status,
            Reason = refund.Reason
        };
    }

    public async Task<List<TransactionResponse>> GetTransactionsAsync()
    {
        var paymentIntentService = new PaymentIntentService();
        var customerService = new CustomerService();
        var chargeService = new ChargeService();

        var paymentIntents = await paymentIntentService.ListAsync(new PaymentIntentListOptions
        {
            Limit = 100
        });

        var list = new List<TransactionResponse>();

        foreach (var pi in paymentIntents.Data)
        {
            string customerName = string.Empty;
            if (!string.IsNullOrWhiteSpace(pi.CustomerId))
            {
                try
                {
                    var cust = await customerService.GetAsync(pi.CustomerId);
                    customerName = cust.Name ?? string.Empty;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Unable to get customer name for {CustomerId}", pi.CustomerId);
                }
            }

            string chargeId = string.Empty;
            bool refunded = false;
            string receiptUrl = string.Empty;

            if (!string.IsNullOrWhiteSpace(pi.LatestChargeId))
            {
                try
                {
                    var charge = await chargeService.GetAsync(pi.LatestChargeId);
                    chargeId = charge.Id;
                    refunded = charge.Refunded;
                    receiptUrl = charge.ReceiptUrl ?? string.Empty;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Unable to get charge for {ChargeId}", pi.LatestChargeId);
                }
            }

            list.Add(new TransactionResponse
            {
                PaymentIntentId = pi.Id,
                CustomerId = pi.CustomerId ?? string.Empty,
                CustomerName = customerName,
                ChargeId = chargeId,
                Amount = pi.Amount / 100M,
                Currency = pi.Currency.ToUpper(),
                Status = pi.Status,
                Created = pi.Created,
                Refunded = refunded,
                ReceiptUrl = receiptUrl
            });
        }

        return list.OrderByDescending(x => x.Created).ToList();
    }
}
