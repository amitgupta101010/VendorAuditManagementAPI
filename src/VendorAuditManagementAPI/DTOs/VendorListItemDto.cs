namespace VendorAuditManagementAPI.DTOs;

public sealed class VendorListItemDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Industry { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public int FindingCount { get; set; }

    public int OpenFindingCount { get; set; }

    public DateTime? LastFindingDate { get; set; }
}
