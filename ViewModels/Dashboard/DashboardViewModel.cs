namespace PulseGEO.ViewModels.Dashboard;

public class DashboardViewModel
{
    public bool HasBrandProfile { get; set; }
    public string? BrandName { get; set; }
    public int OverallShareOfVoice { get; set; }
    public int ActiveCompetitorCount { get; set; }
    public int TotalAuditCount { get; set; }
    public IList<AuditHistoryItem> AuditHistory { get; set; } = new List<AuditHistoryItem>();
}

public class AuditHistoryItem
{
    public int ReportId { get; set; }
    public DateTime AuditDate { get; set; }
    public int ShareOfVoiceScore { get; set; }
    public string ScoreTrend { get; set; } = "stable";
}
