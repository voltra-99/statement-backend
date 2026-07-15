using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Transactions;

namespace StatementIQ.API.Controllers
{
    // [Authorize]
    public class TransactionsController : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedTransactionsResponse>> GetTransactions([FromQuery] GetTransactionsQuery query)
        {
            return await Mediator.Send(query);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        {
            return await Mediator.Send(new GetTransactionCategoriesQuery());
        }

        [HttpPost("recategorize")]
        public async Task<ActionResult<bool>> Recategorize(RecategorizeTransactionsCommand command)
        {
            return await Mediator.Send(command);
        }

        [HttpPost("create")]
        public async Task<ActionResult<TransactionDto>> Create(CreateTransactionCommand command)
        {
            try
            {
                var result = await Mediator.Send(command);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("bulk-delete")]
        public async Task<ActionResult<bool>> BulkDelete(DeleteTransactionsCommand command)
        {
            return await Mediator.Send(command);
        }
    }
}
