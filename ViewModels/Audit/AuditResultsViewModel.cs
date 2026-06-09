using PulseGEO.Models;

namespace PulseGEO.ViewModels.Audit;

public class AuditResultsViewModel
{
    public int ReportId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public DateTime AuditDate { get; set; }
    public int OverallShareOfVoiceScore { get; set; }
    public ModelBreakdown ModelBreakdown { get; set; } = new();
    public string SimulatedAiResponseSnippet { get; set; } = string.Empty;
    public IList<GeoChecklistItem> ChecklistItems { get; set; } = new List<GeoChecklistItem>();
}
