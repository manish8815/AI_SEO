using System.ComponentModel.DataAnnotations;

namespace PulseGEO.Models;

public class BrandProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string BrandName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string TargetIndustry { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string WebsiteUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string TargetKeywords { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
    public ICollection<GeoAuditReport> AuditReports { get; set; } = new List<GeoAuditReport>();
}
