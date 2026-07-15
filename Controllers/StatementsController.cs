using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Statements;

namespace StatementIQ.API.Controllers
{
    
    public class StatementsController : ApiControllerBase
    {
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<StatementResponse>> Upload(
            [FromForm] IFormFile file,
            [FromForm] string? bankName,
            [FromForm] string? accountMasked)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            using var memoryStream = new System.IO.MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();

            var title = file.FileName;
            var fileUrl = $"/secure_storage/{Guid.NewGuid()}_{title}"; // Mock path

            var command = new UploadStatementCommand(title, bankName ?? "Unknown Bank", accountMasked ?? "XXXX-XXXX-9999", fileUrl, fileBytes);
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<StatementResponse>>> GetStatements()
        {
            return await Mediator.Send(new GetStatementsQuery());
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteStatement(Guid id)
        {
            var result = await Mediator.Send(new DeleteStatementCommand(id));
            if (!result) return NotFound();
            return Ok(result);
        }
    }
}
