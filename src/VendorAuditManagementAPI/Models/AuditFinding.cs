namespace VendorAuditManagementAPI.Models;

public sealed class AuditFinding
{
    public Guid Id { get; set; }

    public FindingSeverity Severity { get; set; }

    public FindingStatus Status { get; set; }

    public string Note { get; set; } = string.Empty;

    public DateTime Date { get; set; }
}
