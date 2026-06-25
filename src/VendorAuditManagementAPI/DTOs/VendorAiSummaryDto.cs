namespace VendorAuditManagementAPI.DTOs;

public sealed class VendorAiSummaryDto
{
    public Guid VendorId { get; set; }

    public string VendorName { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string SuggestedRiskRating { get; set; } = string.Empty;

    public string Reasoning { get; set; } = string.Empty;
}
