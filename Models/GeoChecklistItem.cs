namespace PulseGEO.Models;

public class GeoChecklistItem
{
    public string TaskName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? CodePayload { get; set; }
    public string? CodeLanguage { get; set; }
}
