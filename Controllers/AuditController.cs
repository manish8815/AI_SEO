using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseGEO.Data;
using PulseGEO.Models;
using PulseGEO.Services;
using PulseGEO.ViewModels.Audit;

namespace PulseGEO.Controllers;

[Authorize]
public class AuditController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IGeoEngineService _geoEngineService;
    private readonly IEmailNotificationService _emailService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AuditController> _logger;

    public AuditController(
        ApplicationDbContext dbContext,
        IGeoEngineService geoEngineService,
        IEmailNotificationService emailService,
        UserManager<ApplicationUser> userManager,
        IServiceScopeFactory scopeFactory,
        ILogger<AuditController> logger)
    {
        _dbContext = dbContext;
        _geoEngineService = geoEngineService;
        _emailService = emailService;
        _userManager = userManager;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Run()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _dbContext.BrandProfiles.FirstOrDefaultAsync(b => b.UserId == userId);

            if (profile == null)
            {
                TempData["ErrorMessage"] = "Please configure your brand profile before running an audit.";
                return RedirectToAction("Manage", "Brand");
            }

            var model = new AuditRunViewModel
            {
                BrandName = profile.BrandName,
                TargetIndustry = profile.TargetIndustry,
                WebsiteUrl = profile.WebsiteUrl,
                TargetKeywords = profile.TargetKeywords
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading audit run page");
            TempData["ErrorMessage"] = "Unable to load audit workspace. Please try again.";
            return RedirectToAction("Index", "Dashboard");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExecuteScan()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _dbContext.BrandProfiles.FirstOrDefaultAsync(b => b.UserId == userId);

            if (profile == null)
            {
                return Json(new { success = false, message = "Brand profile not found. Please configure your brand first." });
            }

            var previousAudits = await _dbContext.GeoAuditReports
                .Where(r => r.BrandProfileId == profile.Id)
                .OrderByDescending(r => r.AuditDate)
                .ToListAsync();

            var report = await _geoEngineService.RunAuditAsync(profile);

            if (report.OverallShareOfVoiceScore < 20)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.Email != null)
                {
                    var resultsLink = Url.Action(nameof(Results), "Audit", new { id = report.Id }, Request.Scheme)!;
                    var orgName = user.OrganizationName;
                    var brandName = profile.BrandName;
                    var score = report.OverallShareOfVoiceScore;
                    var email = user.Email;

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var emailService = scope.ServiceProvider.GetRequiredService<IEmailNotificationService>();
                            await emailService.SendCriticalScoreDropAlertAsync(email, orgName, brandName, score, resultsLink);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to send critical score drop alert to {Email}", email);
                        }
                    });
                }
            }

            return Json(new { success = true, reportId = report.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GEO audit scan");
            return Json(new { success = false, message = "Audit scan failed. Please try again." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Results(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var report = await _dbContext.GeoAuditReports
                .Include(r => r.BrandProfile)
                .FirstOrDefaultAsync(r => r.Id == id && r.BrandProfile!.UserId == userId);

            if (report == null)
            {
                TempData["ErrorMessage"] = "Audit report not found.";
                return RedirectToAction("Index", "Dashboard");
            }

            var breakdown = JsonSerializer.Deserialize<ModelBreakdown>(report.ModelBreakdownJson) ?? new ModelBreakdown();
            var checklist = JsonSerializer.Deserialize<List<GeoChecklistItem>>(report.ActionableChecklistJson) ?? new List<GeoChecklistItem>();

            var model = new AuditResultsViewModel
            {
                ReportId = report.Id,
                BrandName = report.BrandProfile!.BrandName,
                AuditDate = report.AuditDate,
                OverallShareOfVoiceScore = report.OverallShareOfVoiceScore,
                ModelBreakdown = breakdown,
                SimulatedAiResponseSnippet = report.SimulatedAiResponseSnippet,
                ChecklistItems = checklist
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading audit results for report {ReportId}", id);
            TempData["ErrorMessage"] = "Unable to load audit results. Please try again.";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
