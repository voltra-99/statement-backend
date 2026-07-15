using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.AuditLogs;

namespace StatementIQ.API.Controllers
{
    // [Authorize]
    public class AuditLogController : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<AuditLogDto>>> GetAuditLogs()
        {
            return await Mediator.Send(new GetAuditLogsQuery());
        }
    }
}
