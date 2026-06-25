namespace VendorAuditManagementAPI.Data;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string FilePath { get; set; } = "App_Data/vendors.json";
}
