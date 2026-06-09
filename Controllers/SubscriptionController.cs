using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PulseGEO.Models;
using PulseGEO.Utilities;
using PulseGEO.ViewModels.Subscription;

namespace PulseGEO.Controllers;

[Authorize]
public class SubscriptionController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<SubscriptionController> _logger;

    public SubscriptionController(UserManager<ApplicationUser> userManager, ILogger<SubscriptionController> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var plans = new List<SubscriptionPlan>
            {
                new()
                {
                    Name = "Free Trial",
                    MonthlyPriceInr = 0,
                    FormattedPrice = CurrencyFormatter.FormatInr(0),
                    Features = ["1 Brand Profile", "3 Audit Scans / month", "Basic Checklist", "Email Alerts"],
                    IsCurrent = user.ActiveSubscriptionTier == "Free Trial"
                },
                new()
                {
                    Name = "Growth",
                    MonthlyPriceInr = 2500,
                    FormattedPrice = CurrencyFormatter.FormatInr(2500) + "/mo",
                    Features = ["3 Brand Profiles", "Unlimited Audits", "Advanced Analytics", "Priority Support", "Competitor Tracking"],
                    IsCurrent = user.ActiveSubscriptionTier == "Growth"
                },
                new()
                {
                    Name = "Enterprise",
                    MonthlyPriceInr = 15000,
                    FormattedPrice = CurrencyFormatter.FormatInr(15000) + "/mo",
                    Features = ["Unlimited Brands", "API Access", "Custom Integrations", "Dedicated Account Manager", "White-label Reports"],
                    IsCurrent = user.ActiveSubscriptionTier == "Enterprise"
                }
            };

            var model = new SubscriptionViewModel
            {
                OrganizationName = user.OrganizationName,
                ActiveTier = user.ActiveSubscriptionTier,
                Plans = plans
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading subscription page");
            TempData["ErrorMessage"] = "Unable to load subscription details. Please try again.";
            return View(new SubscriptionViewModel());
        }
    }
}
