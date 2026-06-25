using VendorAuditManagementAPI.DTOs;
using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.AI;

public interface IVendorAiSummaryService
{
    Task<AiSummaryResponse> SummarizeAsync(Vendor vendor, CancellationToken cancellationToken = default);
}
