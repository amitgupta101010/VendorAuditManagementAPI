using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.DTOs;

public sealed class VendorDetailsDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Industry { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public IReadOnlyList<AuditFinding> Findings { get; set; } = [];
}
