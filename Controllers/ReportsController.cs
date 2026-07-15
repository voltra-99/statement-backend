using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Reports;

namespace StatementIQ.API.Controllers
{
    // [Authorize]
    public class ReportsController : ApiControllerBase
    {
        [HttpGet("summary")]
        public async Task<ActionResult<ReportSummaryResponse>> GetSummary([FromQuery] DateTimeOffset? startDate, [FromQuery] DateTimeOffset? endDate)
        {
            return await Mediator.Send(new GetReportsSummaryQuery(startDate, endDate));
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] string? bankName, [FromQuery] string? categoryName)
        {
            var response = await Mediator.Send(new ExportTransactionsQuery(bankName, categoryName));
            var bytes = System.Text.Encoding.UTF8.GetBytes(response.CsvContent);
            return File(bytes, "text/csv", response.FileName);
        }
    }
}
