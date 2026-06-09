namespace PulseGEO.Models;

public class GeoAuditReport
{
    public int Id { get; set; }
    public int BrandProfileId { get; set; }
    public DateTime AuditDate { get; set; } = DateTime.UtcNow;
    public int OverallShareOfVoiceScore { get; set; }
    public string ModelBreakdownJson { get; set; } = "{}";
    public string SimulatedAiResponseSnippet { get; set; } = string.Empty;
    public string ActionableChecklistJson { get; set; } = "[]";

    public BrandProfile? BrandProfile { get; set; }
}
