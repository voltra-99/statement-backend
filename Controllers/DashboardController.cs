using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Dashboard;

namespace StatementIQ.API.Controllers
{
    // [Authorize]
    public class DashboardController : ApiControllerBase
    {
        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsResponse>> GetStats()
        {
            return await Mediator.Send(new GetDashboardStatsQuery());
        }

        [HttpGet("charts")]
        public async Task<ActionResult<DashboardChartsResponse>> GetCharts()
        {
            return await Mediator.Send(new GetDashboardChartsQuery());
        }

        [HttpGet("recent-uploads")]
        public async Task<ActionResult<List<RecentUploadResponse>>> GetRecentUploads()
        {
            return await Mediator.Send(new GetRecentUploadsQuery());
        }
    }
}
