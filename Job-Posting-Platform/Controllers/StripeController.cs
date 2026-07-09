using Job_Posting_Platform.Data;
using Job_Posting_Platform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;

namespace Job_Posting_Platform.Controllers
{

    [Authorize(Roles = "Recruiter")]
    public class StripeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _config;

        public StripeController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IConfiguration config)
        {
            _context = context;
            _userManager = userManager;
            _config = config;
        }

        public async Task<IActionResult> CreateCheckoutSession()
        {
            var userId = _userManager.GetUserId(User);

            var recruiter =  _context.RecruiterProfiles
                .FirstOrDefault(r => r.UserId == userId);

            if (recruiter == null)
                return RedirectToAction("Create", "RecruiterProfiles");

            var domain = $"{Request.Scheme}://{Request.Host}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    Price = _config["Stripe:PriceId"],
                    Quantity = 1
                }
            },
                SuccessUrl = domain + "/Stripe/Success?recruiterId=" + recruiter.Id,
                CancelUrl = domain + "/Stripe/Cancel"
            };

            var service = new SessionService();
            Session session = service.Create(options);

            return Redirect(session.Url);
        }

        public async Task<IActionResult> Success(int recruiterId)
        {
            var membership = new PremiumMembership
            {
                RecruiterProfileId = recruiterId,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1)
            };

            _context.PremiumMemberships.Add(membership);
            await _context.SaveChangesAsync();

            TempData["Message"] = "You are now a Premium Recruiter!";
            return RedirectToAction("Details", "RecruiterProfiles");
        }

        public IActionResult Cancel()
        {
            TempData["Message"] = "Payment canceled.";
            return RedirectToAction("Details", "RecruiterProfiles");
        }
    }
}
