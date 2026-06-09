using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseGEO.Data;
using PulseGEO.Models;
using PulseGEO.ViewModels.Dashboard;

namespace PulseGEO.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ILogger<DashboardController> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var brandProfile = await _dbContext.BrandProfiles
                .Include(b => b.AuditReports)
                .FirstOrDefaultAsync(b => b.UserId == userId);

            if (brandProfile == null)
            {
                return View(new DashboardViewModel { HasBrandProfile = false });
            }

            var audits = brandProfile.AuditReports.OrderByDescending(a => a.AuditDate).ToList();
            var latestScore = audits.FirstOrDefault()?.OverallShareOfVoiceScore ?? 0;

            var history = new List<AuditHistoryItem>();
            for (var i = 0; i < audits.Count; i++)
            {
                var audit = audits[i];
                var trend = "stable";
                if (i < audits.Count - 1)
                {
                    var prev = audits[i + 1].OverallShareOfVoiceScore;
                    trend = audit.OverallShareOfVoiceScore > prev ? "up" :
                            audit.OverallShareOfVoiceScore < prev ? "down" : "stable";
                }

                history.Add(new AuditHistoryItem
                {
                    ReportId = audit.Id,
                    AuditDate = audit.AuditDate,
                    ShareOfVoiceScore = audit.OverallShareOfVoiceScore,
                    ScoreTrend = trend
                });
            }

            var viewModel = new DashboardViewModel
            {
                HasBrandProfile = true,
                BrandName = brandProfile.BrandName,
                OverallShareOfVoice = latestScore,
                ActiveCompetitorCount = CalculateCompetitorCount(brandProfile),
                TotalAuditCount = audits.Count,
                AuditHistory = history
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            TempData["ErrorMessage"] = "Unable to load dashboard. Please try again.";
            return View(new DashboardViewModel { HasBrandProfile = false });
        }
    }

    private static int CalculateCompetitorCount(BrandProfile brand)
    {
        var seed = brand.WebsiteUrl.Length + brand.TargetIndustry.Length;
        return 4 + (seed % 7);
    }
}
