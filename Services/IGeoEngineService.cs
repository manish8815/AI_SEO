using PulseGEO.Models;

namespace PulseGEO.Services;

public interface IGeoEngineService
{
    Task<GeoAuditReport> RunAuditAsync(BrandProfile brandProfile, CancellationToken cancellationToken = default);
}
