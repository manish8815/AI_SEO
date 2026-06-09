using Microsoft.AspNetCore.Identity;

namespace PulseGEO.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string ActiveSubscriptionTier { get; set; } = "Free Trial";

    public ICollection<BrandProfile> BrandProfiles { get; set; } = new List<BrandProfile>();
}
