using System.ComponentModel.DataAnnotations;

namespace PulseGEO.ViewModels.Brand;

public class BrandProfileViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Brand name is required.")]
    [Display(Name = "Brand Name")]
    [StringLength(200, MinimumLength = 2)]
    public string BrandName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Target industry is required.")]
    [Display(Name = "Target Industry")]
    [StringLength(200, MinimumLength = 2)]
    public string TargetIndustry { get; set; } = string.Empty;

    [Required(ErrorMessage = "Website URL is required.")]
    [Url(ErrorMessage = "Please enter a valid website URL.")]
    [Display(Name = "Website URL")]
    public string WebsiteUrl { get; set; } = string.Empty;

    [Required(ErrorMessage = "Target keywords are required.")]
    [Display(Name = "Target Keywords")]
    [StringLength(2000, MinimumLength = 5)]
    public string TargetKeywords { get; set; } = string.Empty;
}
