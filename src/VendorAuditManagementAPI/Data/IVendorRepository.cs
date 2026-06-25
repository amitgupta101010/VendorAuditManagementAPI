using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.Data;

public interface IVendorRepository
{
    Task<IReadOnlyList<Vendor>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Vendor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Vendor> CreateAsync(Vendor vendor, CancellationToken cancellationToken = default);
}
