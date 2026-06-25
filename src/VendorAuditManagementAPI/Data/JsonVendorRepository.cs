using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.Data;

public sealed class JsonVendorRepository : IVendorRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;

    public JsonVendorRepository(IWebHostEnvironment environment, IOptions<StorageOptions> storageOptions)
    {
        var relativePath = storageOptions.Value.FilePath;
        _filePath = Path.IsPathRooted(relativePath)
            ? relativePath
            : Path.Combine(environment.ContentRootPath, relativePath);
    }

    public async Task<IReadOnlyList<Vendor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await EnsureSeededAsync(cancellationToken);

            await using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var vendors = await JsonSerializer.DeserializeAsync<List<Vendor>>(stream, SerializerOptions, cancellationToken);
            return vendors ?? [];
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Vendor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vendors = await GetAllAsync(cancellationToken);
        return vendors.FirstOrDefault(vendor => vendor.Id == id);
    }

    public async Task<Vendor> CreateAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await EnsureSeededAsync(cancellationToken);

            var vendors = await ReadAllAsync(cancellationToken);

            var candidate = new Vendor
            {
                Id = vendor.Id == Guid.Empty ? Guid.NewGuid() : vendor.Id,
                Name = vendor.Name.Trim(),
                Industry = vendor.Industry.Trim(),
                Country = vendor.Country.Trim(),
                Findings = vendor.Findings ?? []
            };

            vendors.Add(candidate);

            await using var writeStream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            await JsonSerializer.SerializeAsync(writeStream, vendors, SerializerOptions, cancellationToken);

            return candidate;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Vendor>> ReadAllAsync(CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        return await JsonSerializer.DeserializeAsync<List<Vendor>>(stream, SerializerOptions, cancellationToken) ?? [];
    }

    private async Task EnsureSeededAsync(CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(_filePath))
        {
            return;
        }

        var seedData = VendorSeedData.Create();
        await using var stream = new FileStream(_filePath, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
        await JsonSerializer.SerializeAsync(stream, seedData, SerializerOptions, cancellationToken);
    }
}
