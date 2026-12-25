using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Herzz.Services.Payments;

/// <summary>Jedino mjesto koje poziva Stripe. Ostatak sistema ne zavisi od Stripe tipova.</summary>
public sealed class StripeGateway(HttpClient httpClient, IOptions<StripeOptions> options)
{
    public const string Currency = "BAM";

    private const int SmallestUnitsPerMark = 100;
    private const int SessionValidMinutes = 31;

    private readonly StripeClient _client = new(
        options.Value.SecretKey, httpClient: new SystemNetHttpClient(httpClient));

    public Task<CheckoutSession> CreateSessionAsync(
        int appointmentId, string serviceName, decimal amount, string clientEmail, CancellationToken cancellationToken) =>
        ExecuteAsync(async () =>
        {
            var session = await new SessionService(_client).CreateAsync(new SessionCreateOptions
            {
                Mode = "payment",
                CustomerEmail = clientEmail,
                ExpiresAt = DateTime.UtcNow.AddMinutes(SessionValidMinutes),
                SuccessUrl = $"{options.Value.ReturnUrl}/success?appointmentId={appointmentId}",
                CancelUrl = $"{options.Value.ReturnUrl}/cancel?appointmentId={appointmentId}",
                LineItems =
                [
                    new SessionLineItemOptions
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = Currency.ToLowerInvariant(),
                            UnitAmount = ToSmallestUnit(amount),
                            ProductData = new SessionLineItemPriceDataProductDataOptions { Name = serviceName }
                        }
                    }
                ]
            }, cancellationToken: cancellationToken);
            return Map(session);
        });

    public Task<CheckoutSession> GetSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(async () =>
            Map(await new SessionService(_client).GetAsync(sessionId, cancellationToken: cancellationToken)));

    public Task<CheckoutSession> ExpireSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(async () =>
            Map(await new SessionService(_client).ExpireAsync(sessionId, cancellationToken: cancellationToken)));

    /// <summary>Isti idempotencyKey uvijek vraća isti povrat, pa ponovljen poziv ne vraća novac dva puta.</summary>
    public Task<(string Id, RefundStatus Status)> CreateRefundAsync(
        string paymentIntentId, decimal amount, string idempotencyKey, CancellationToken cancellationToken) =>
        ExecuteAsync(async () => Map(await new RefundService(_client).CreateAsync(
            new RefundCreateOptions { PaymentIntent = paymentIntentId, Amount = ToSmallestUnit(amount) },
            new RequestOptions { IdempotencyKey = idempotencyKey },
            cancellationToken)));

    public Task<(string Id, RefundStatus Status)> GetRefundAsync(
        string refundId, CancellationToken cancellationToken) =>
        ExecuteAsync(async () =>
            Map(await new RefundService(_client).GetAsync(refundId, cancellationToken: cancellationToken)));

    private static async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception exception) when (exception is StripeException or HttpRequestException)
        {
            throw new PaymentProviderException(exception);
        }
    }

    private static CheckoutSession Map(Session session) => new()
    {
        Id = session.Id,
        Url = session.Url,
        IsPaid = session.PaymentStatus == "paid",
        IsExpired = session.Status == "expired",
        PaidAmount = (session.AmountTotal ?? 0) / (decimal)SmallestUnitsPerMark,
        PaymentIntentId = session.PaymentIntentId
    };

    private static (string Id, RefundStatus Status) Map(Refund refund) => (refund.Id, refund.Status switch
    {
        "succeeded" => RefundStatus.Succeeded,
        "failed" or "canceled" => RefundStatus.Failed,
        _ => RefundStatus.Pending
    });

    private static long ToSmallestUnit(decimal amount) => (long)(amount * SmallestUnitsPerMark);
}
