namespace VendorAuditManagementAPI.Models;

public sealed class Vendor
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Industry { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public List<AuditFinding> Findings { get; set; } = [];
}
