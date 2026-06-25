using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using VendorAuditManagementAPI.DTOs;
using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.AI;

public sealed class OllamaVendorAiSummaryService : IVendorAiSummaryService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaVendorAiSummaryService(HttpClient httpClient, Microsoft.Extensions.Options.IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<AiSummaryResponse> SummarizeAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        var prompt = BuildPrompt(vendor);

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/generate", new
            {
                model = _options.Model,
                prompt,
                stream = false
            }, JsonOptions, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(JsonOptions, cancellationToken);
                var text = payload?.Response?.Trim();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return new AiSummaryResponse
                    {
                        Summary = ExtractSection(text, "Summary") ?? text,
                        KeyFindings = BuildKeyFindings(vendor),
                        SuggestedRiskRating = ExtractSection(text, "Risk Rating") ?? DetermineRiskRating(vendor),
                        Reasoning = ExtractSection(text, "Reasoning") ?? BuildReasoning(vendor),
                        Provider = "ollama"
                    };
                }
            }
        }
        catch
        {
            // Fall back to deterministic output below.
        }

        return BuildFallbackResponse(vendor);
    }

    private static string BuildPrompt(Vendor vendor)
    {
        var findingsText = string.Join(Environment.NewLine, vendor.Findings.Select(finding => $"- [{finding.Date:yyyy-MM-dd}] {finding.Severity} / {finding.Status}: {finding.Note}"));

        return $"""
You are summarizing audit findings for a vendor.

Vendor: {vendor.Name}
Industry: {vendor.Industry}
Country: {vendor.Country}

Findings:
{findingsText}

Return a concise plain-text response with exactly these sections:
Summary:
Risk Rating:
Reasoning:

Base the risk rating only on the findings above.
""";
    }

    private static AiSummaryResponse BuildFallbackResponse(Vendor vendor)
    {
        return new AiSummaryResponse
        {
            Summary = BuildSummary(vendor),
            KeyFindings = BuildKeyFindings(vendor),
            SuggestedRiskRating = DetermineRiskRating(vendor),
            Reasoning = BuildReasoning(vendor),
            Provider = "heuristic-fallback"
        };
    }

    private static IReadOnlyList<string> BuildKeyFindings(Vendor vendor)
    {
        return vendor.Findings
            .OrderByDescending(finding => finding.Severity)
            .ThenBy(finding => finding.Status != FindingStatus.Open)
            .ThenByDescending(finding => finding.Date)
            .Take(3)
            .Select(finding => $"[{finding.Severity}/{finding.Status}] {finding.Note}")
            .ToArray();
    }

    private static string BuildSummary(Vendor vendor)
    {
        var openHigh = vendor.Findings.Count(finding => finding.Status == FindingStatus.Open && finding.Severity == FindingSeverity.High);
        var openTotal = vendor.Findings.Count(finding => finding.Status is FindingStatus.Open or FindingStatus.InReview);

        return $"{vendor.Name} has {vendor.Findings.Count} findings, including {openHigh} open high-severity items and {openTotal} active issues.";
    }

    private static string DetermineRiskRating(Vendor vendor)
    {
        var openHigh = vendor.Findings.Count(finding => finding.Status == FindingStatus.Open && finding.Severity == FindingSeverity.High);
        var openMedium = vendor.Findings.Count(finding => finding.Status == FindingStatus.Open && finding.Severity == FindingSeverity.Medium);
        var activeFindings = vendor.Findings.Count(finding => finding.Status is FindingStatus.Open or FindingStatus.InReview);

        if (openHigh >= 2 || activeFindings >= 3)
        {
            return "High";
        }

        if (openHigh >= 1 || openMedium >= 2 || activeFindings >= 2)
        {
            return "Medium";
        }

        return "Low";
    }

    private static string BuildReasoning(Vendor vendor)
    {
        var highOpen = vendor.Findings.Where(finding => finding.Status == FindingStatus.Open && finding.Severity == FindingSeverity.High).ToList();
        var active = vendor.Findings.Count(finding => finding.Status is FindingStatus.Open or FindingStatus.InReview);
        var latest = vendor.Findings.OrderByDescending(finding => finding.Date).FirstOrDefault();

        var builder = new StringBuilder();
        builder.Append($"There are {active} active findings.");

        if (highOpen.Count > 0)
        {
            builder.Append($" Open high-severity issues include: {string.Join("; ", highOpen.Select(finding => finding.Note))}.");
        }

        if (latest is not null)
        {
            builder.Append($" Most recent finding is from {latest.Date:yyyy-MM-dd}.");
        }

        builder.Append($" This supports a {DetermineRiskRating(vendor)} risk rating.");

        return builder.ToString();
    }

    private static string? ExtractSection(string text, string sectionName)
    {
        var startIndex = text.IndexOf(sectionName + ":", StringComparison.OrdinalIgnoreCase);
        if (startIndex < 0)
        {
            return null;
        }

        startIndex += sectionName.Length + 1;
        var remaining = text[startIndex..].TrimStart();

        var nextSectionIndex = remaining.IndexOf("\n", StringComparison.Ordinal);
        return nextSectionIndex >= 0 ? remaining[..nextSectionIndex].Trim() : remaining.Trim();
    }

    private sealed class OllamaGenerateResponse
    {
        public string? Response { get; set; }
    }
}
