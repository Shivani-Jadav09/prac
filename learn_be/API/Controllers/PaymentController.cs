// API/Controllers/UserController.cs
using Entities.DBContext;
using Entities.Model;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;



namespace Learn_BE.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;
    public UserController(AppDbContext context)
    {
        _context=context;
    }
   [HttpPost("create-session")]
    public IActionResult CreateSession([FromBody] PaymentRequestDto request)
    {
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },

            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "inr",
                        UnitAmount = request.Amount, // amount in paise
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "HomeCare Service"
                        }
                    },
                    Quantity = 1
                }
            },

            Mode = "payment",

            SuccessUrl = "http://localhost:4200/success",
            CancelUrl = "http://localhost:4200/cancel"
        };

        var service = new SessionService();
        Session session = service.Create(options);
        var payment=new Payment{
            Amount=request.Amount,
            Status="Pending",
            StripeSessionId=session.Id
        };


        return Ok(new { url = session.Url });
    }


    [HttpPost("webhook")]
    public async Task<IActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        var stripeEvent = Stripe.EventUtility.ConstructEvent(
            json,
            Request.Headers["Stripe-Signature"],
            "YOUR_WEBHOOK_SECRET"
        );

        if (stripeEvent.Type == "checkout.session.completed")
        {
            var session = stripeEvent.Data.Object as Session;

            var payment = _context.Payments
                .FirstOrDefault(p => p.StripeSessionId == session.Id);

            if (payment != null)
            {
                payment.Status = "Paid";
                await _context.SaveChangesAsync();
            }
        }

        return Ok();
    }
}