using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorAuditManagementAPI.AI;
using VendorAuditManagementAPI.Data;
using VendorAuditManagementAPI.DTOs;
using VendorAuditManagementAPI.Models;

namespace VendorAuditManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class VendorsController : ControllerBase
{
    private readonly IVendorRepository _vendorRepository;
    private readonly IVendorAiSummaryService _aiSummaryService;

    public VendorsController(IVendorRepository vendorRepository, IVendorAiSummaryService aiSummaryService)
    {
        _vendorRepository = vendorRepository;
        _aiSummaryService = aiSummaryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VendorListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<VendorListItemDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var vendors = await _vendorRepository.GetAllAsync(cancellationToken);

        var response = vendors
            .OrderBy(vendor => vendor.Name)
            .Select(vendor => new VendorListItemDto
            {
                Id = vendor.Id,
                Name = vendor.Name,
                Industry = vendor.Industry,
                Country = vendor.Country,
                FindingCount = vendor.Findings.Count,
                OpenFindingCount = vendor.Findings.Count(finding => finding.Status is FindingStatus.Open or FindingStatus.InReview),
                LastFindingDate = vendor.Findings.Count == 0 ? null : vendor.Findings.MaxBy(finding => finding.Date)?.Date
            })
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VendorDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VendorDetailsDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var vendor = await _vendorRepository.GetByIdAsync(id, cancellationToken);
        if (vendor is null)
        {
            return NotFound();
        }

        return Ok(new VendorDetailsDto
        {
            Id = vendor.Id,
            Name = vendor.Name,
            Industry = vendor.Industry,
            Country = vendor.Country,
            Findings = vendor.Findings
                .OrderByDescending(finding => finding.Date)
                .ToArray()
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(VendorDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VendorDetailsDto>> CreateAsync([FromBody] CreateVendorRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Industry) || string.IsNullOrWhiteSpace(request.Country))
        {
            return BadRequest("Name, industry, and country are required.");
        }

        var created = await _vendorRepository.CreateAsync(new Vendor
        {
            Name = request.Name,
            Industry = request.Industry,
            Country = request.Country,
            Findings = []
        }, cancellationToken);

        var response = new VendorDetailsDto
        {
            Id = created.Id,
            Name = created.Name,
            Industry = created.Industry,
            Country = created.Country,
            Findings = created.Findings
        };

        return Created($"/api/vendors/{created.Id}", response);
    }

    [HttpGet("{id:guid}/ai-summary")]
    [ProducesResponseType(typeof(AiSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AiSummaryResponse>> GetAiSummaryAsync(Guid id, CancellationToken cancellationToken)
    {
        var vendor = await _vendorRepository.GetByIdAsync(id, cancellationToken);
        if (vendor is null)
        {
            return NotFound();
        }

        var summary = await _aiSummaryService.SummarizeAsync(vendor, cancellationToken);
        return Ok(summary);
    }
}
