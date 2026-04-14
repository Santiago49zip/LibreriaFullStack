using Application.DTOs.Reports;

namespace Application.Abstractions.Reports;

public interface IReportsRepository
{
    Task<ReportsSummaryDto> GetSummaryAsync();
}