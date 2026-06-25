namespace VendorAuditManagementAPI.DTOs;

public sealed class CreateVendorRequest
{
    public string Name { get; set; } = string.Empty;

    public string Industry { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;
}
