namespace VendorAuditManagementAPI.DTOs;

public sealed class AiSummaryResponse
{
    public string Summary { get; set; } = string.Empty;

    public IReadOnlyList<string> KeyFindings { get; set; } = [];

    public string SuggestedRiskRating { get; set; } = string.Empty;

    public string Reasoning { get; set; } = string.Empty;

    public string Provider { get; set; } = string.Empty;
}
