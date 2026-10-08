using AuthenticationAutherizationAPI.DTOs.Payments;

namespace AuthenticationAutherizationAPI.Services.Interfaces;

public interface IPaymentService
{
    Task<PaymentCustomerResponse> CreateCustomerAsync(CreateCustomerRequest request);

    Task<PaymentProductResponse> CreateProductAsync(CreatePaymentProductRequest request);

    Task<PaymentPriceResponse> CreatePriceAsync(CreatePriceRequest request);

    Task<PaymentMethodResponse> CreatePaymentMethodAsync(AttachPaymentMethodRequest request);

    Task<PaymentIntentResponse> CreatePaymentIntentAsync(CreatePaymentIntentRequest request);

    Task<PaymentIntentResponse> ConfirmPaymentIntentAsync(string paymentIntentId);

    Task<PaymentIntentResponse> GetPaymentIntentStatusAsync(string paymentIntentId);

    Task<PaymentRefundResponse> RefundPaymentAsync(RefundPaymentRequest request);

    Task<List<TransactionResponse>> GetTransactionsAsync();
}
