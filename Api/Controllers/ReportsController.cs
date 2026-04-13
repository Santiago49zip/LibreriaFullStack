using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        [FromServices] ReportQueries reportQueries)
    {
        var result = await reportQueries.GetSummaryAsync();
        return Ok(result);
    }
}