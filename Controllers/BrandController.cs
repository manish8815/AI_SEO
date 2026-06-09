using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseGEO.Data;
using PulseGEO.Models;
using PulseGEO.ViewModels.Brand;

namespace PulseGEO.Controllers;

[Authorize]
public class BrandController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<BrandController> _logger;

    public BrandController(ApplicationDbContext dbContext, ILogger<BrandController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _dbContext.BrandProfiles.FirstOrDefaultAsync(b => b.UserId == userId);

            var model = profile == null
                ? new BrandProfileViewModel()
                : new BrandProfileViewModel
                {
                    Id = profile.Id,
                    BrandName = profile.BrandName,
                    TargetIndustry = profile.TargetIndustry,
                    WebsiteUrl = profile.WebsiteUrl,
                    TargetKeywords = profile.TargetKeywords
                };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading brand profile");
            TempData["ErrorMessage"] = "Unable to load brand settings. Please try again.";
            return View(new BrandProfileViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Manage(BrandProfileViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var existing = await _dbContext.BrandProfiles.FirstOrDefaultAsync(b => b.UserId == userId);

            if (existing == null)
            {
                var profile = new BrandProfile
                {
                    UserId = userId,
                    BrandName = model.BrandName.Trim(),
                    TargetIndustry = model.TargetIndustry.Trim(),
                    WebsiteUrl = model.WebsiteUrl.Trim(),
                    TargetKeywords = model.TargetKeywords.Trim(),
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.BrandProfiles.Add(profile);
            }
            else
            {
                existing.BrandName = model.BrandName.Trim();
                existing.TargetIndustry = model.TargetIndustry.Trim();
                existing.WebsiteUrl = model.WebsiteUrl.Trim();
                existing.TargetKeywords = model.TargetKeywords.Trim();
            }

            await _dbContext.SaveChangesAsync();
            TempData["SuccessMessage"] = "Brand profile saved successfully.";
            return RedirectToAction(nameof(Manage));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving brand profile");
            TempData["ErrorMessage"] = "Unable to save brand profile. Please try again.";
            return View(model);
        }
    }
}
