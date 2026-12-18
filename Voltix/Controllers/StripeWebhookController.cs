using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Controllers
{
    // Stripe byenadi hon (mish el browser): bala login w bala antiforgery, el aman = el signature
    [ApiController]
    [AllowAnonymous]
    [Route("api/stripe/webhook")]
    public class StripeWebhookController : ControllerBase
    {
        private readonly StripeSettings _settings;
        private readonly IStripePaymentService _payments;
        private readonly ILogger<StripeWebhookController> _logger;

        public StripeWebhookController(
            IOptions<StripeSettings> settings,
            IStripePaymentService payments,
            ILogger<StripeWebhookController> logger)
        {
            _settings = settings.Value;
            _payments = payments;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Post()
        {
            if (string.IsNullOrWhiteSpace(_settings.WebhookSecret))
            {
                _logger.LogError("Stripe webhook called but WebhookSecret is not configured");
                return BadRequest();
            }

            // El signature byethasab 3ala el body el khaam bayt b bayt, fa mnqraa bidoun model binding
            string json;
            using (var reader = new StreamReader(Request.Body))
            {
                json = await reader.ReadToEndAsync();
            }

            Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _settings.WebhookSecret,
                    throwOnApiVersionMismatch: false);   // el CLI/dashboard momken ykoun 3a version gher taba3 el library
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Stripe webhook rejected: invalid signature or payload");
                return BadRequest();
            }

            if (stripeEvent.Type != "checkout.session.completed" || stripeEvent.Data.Object is not Session session)
                return Ok();

            var ok = await _payments.HandleCheckoutCompletedAsync(session);
            return ok ? Ok() : StatusCode(StatusCodes.Status500InternalServerError);   // 500 = Stripe byerje3 ybaa3t
        }
    }
}
