using Application.Abstractions.Reports;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(IReportsRepository reportsRepository) : ControllerBase
{
    private readonly IReportsRepository _reportsRepository = reportsRepository;

    /// <summary>
    /// Obtener resumen de reportes
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _reportsRepository.GetSummaryAsync();
        return Ok(result);
    }
}