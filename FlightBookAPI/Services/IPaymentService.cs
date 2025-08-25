using FlightBookAPI.Models.StripeClasses;
using Stripe;
using Stripe.Checkout;

namespace FlightBookAPI.Services
{
    public interface IPaymentService
    {

        Task<Session> CreatePaymentSessionAsync(PaymentRequest request, string email, string baseUrl);

    }
}
