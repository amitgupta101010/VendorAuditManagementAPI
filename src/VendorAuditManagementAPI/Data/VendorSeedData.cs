using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.Data;

public static class VendorSeedData
{
    public static IReadOnlyList<Vendor> Create() =>
    [
        new Vendor
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Northwind Logistics",
            Industry = "Transportation",
            Country = "US",
            Findings =
            [
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111111"),
                    Severity = FindingSeverity.High,
                    Status = FindingStatus.Open,
                    Note = "Missing current SOC 2 report for the last 12 months.",
                    Date = new DateTime(2026, 05, 11, 0, 0, 0, DateTimeKind.Utc)
                },
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111112"),
                    Severity = FindingSeverity.Medium,
                    Status = FindingStatus.Open,
                    Note = "Quarterly access review evidence was incomplete.",
                    Date = new DateTime(2026, 04, 08, 0, 0, 0, DateTimeKind.Utc)
                }
            ]
        },
        new Vendor
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111112"),
            Name = "BluePeak SaaS",
            Industry = "Software",
            Country = "UK",
            Findings =
            [
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111113"),
                    Severity = FindingSeverity.Low,
                    Status = FindingStatus.Mitigated,
                    Note = "Password policy exceptions were remediated.",
                    Date = new DateTime(2026, 03, 14, 0, 0, 0, DateTimeKind.Utc)
                },
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111114"),
                    Severity = FindingSeverity.Low,
                    Status = FindingStatus.Closed,
                    Note = "Vendor acknowledged security awareness training completed.",
                    Date = new DateTime(2026, 02, 20, 0, 0, 0, DateTimeKind.Utc)
                }
            ]
        },
        new Vendor
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111113"),
            Name = "GreenField Payroll",
            Industry = "Financial Services",
            Country = "IN",
            Findings =
            [
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111115"),
                    Severity = FindingSeverity.High,
                    Status = FindingStatus.Open,
                    Note = "Privileged access accounts are not subject to MFA enforcement.",
                    Date = new DateTime(2026, 05, 23, 0, 0, 0, DateTimeKind.Utc)
                },
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111116"),
                    Severity = FindingSeverity.Medium,
                    Status = FindingStatus.Open,
                    Note = "Incident response tabletop exercise has not been documented for this year.",
                    Date = new DateTime(2026, 04, 30, 0, 0, 0, DateTimeKind.Utc)
                },
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111117"),
                    Severity = FindingSeverity.Medium,
                    Status = FindingStatus.InReview,
                    Note = "Data retention schedule requires legal approval.",
                    Date = new DateTime(2026, 04, 02, 0, 0, 0, DateTimeKind.Utc)
                }
            ]
        },
        new Vendor
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111114"),
            Name = "Vertex Claims",
            Industry = "Insurance",
            Country = "CA",
            Findings =
            [
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111118"),
                    Severity = FindingSeverity.Medium,
                    Status = FindingStatus.Mitigated,
                    Note = "Vendor provided evidence of encryption at rest controls.",
                    Date = new DateTime(2026, 03, 19, 0, 0, 0, DateTimeKind.Utc)
                }
            ]
        },
        new Vendor
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111115"),
            Name = "Summit Health Exchange",
            Industry = "Healthcare",
            Country = "US",
            Findings =
            [
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111119"),
                    Severity = FindingSeverity.High,
                    Status = FindingStatus.Open,
                    Note = "PHI access logs were not retained for the full policy period.",
                    Date = new DateTime(2026, 05, 29, 0, 0, 0, DateTimeKind.Utc)
                },
                new AuditFinding
                {
                    Id = Guid.Parse("21111111-1111-1111-1111-111111111120"),
                    Severity = FindingSeverity.High,
                    Status = FindingStatus.Open,
                    Note = "Backup restore test evidence is missing for the last quarter.",
                    Date = new DateTime(2026, 05, 12, 0, 0, 0, DateTimeKind.Utc)
                }
            ]
        }
    ];
}
