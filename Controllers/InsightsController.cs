using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Insights;

namespace StatementIQ.API.Controllers
{
    [Authorize]
    public class InsightsController : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<InsightsPageResponse>> GetInsights()
        {
            return await Mediator.Send(new GetInsightsQuery());
        }

        [HttpPost("ask")]
        public async Task<ActionResult<AskAiResponse>> AskAi(AskAiQuery query)
        {
            return await Mediator.Send(query);
        }
    }
}
