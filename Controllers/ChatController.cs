using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Chat;

namespace StatementIQ.API.Controllers
{
    [Authorize]
    public class ChatController : ApiControllerBase
    {
        [HttpGet("conversations")]
        public async Task<ActionResult<List<ChatConversationDto>>> GetConversations()
        {
            return await Mediator.Send(new GetConversationsQuery());
        }

        [HttpGet("conversations/{id}/messages")]
        public async Task<ActionResult<List<ChatMessageDto>>> GetMessages(Guid id)
        {
            try
            {
                return await Mediator.Send(new GetMessagesQuery(id));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("send")]
        public async Task<ActionResult<ChatMessageDto>> SendMessage(SendChatMessageCommand command)
        {
            try
            {
                return await Mediator.Send(command);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("conversations")]
        public async Task<ActionResult<ChatConversationDto>> CreateConversation(CreateConversationCommand command)
        {
            return await Mediator.Send(command);
        }
    }
}
