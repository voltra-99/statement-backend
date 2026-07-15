using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StatementIQ.Application.Features.Admin;

namespace StatementIQ.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class AdminController : ApiControllerBase
    {
        [HttpGet("users")]
        public async Task<ActionResult<List<UserListItemDto>>> GetUsers()
        {
            return await Mediator.Send(new GetUsersQuery());
        }

        [HttpPost("users")]
        public async Task<ActionResult<bool>> CreateUser(CreateUserCommand command)
        {
            return await Mediator.Send(command);
        }

        [HttpPut("users")]
        public async Task<ActionResult<bool>> UpdateUser(UpdateUserCommand command)
        {
            return await Mediator.Send(command);
        }

        [HttpDelete("users/{id}")]
        public async Task<ActionResult<bool>> DeleteUser(Guid id)
        {
            return await Mediator.Send(new DeleteUserCommand(id));
        }

        [HttpGet("roles")]
        public async Task<ActionResult<List<RoleListItemDto>>> GetRoles()
        {
            return await Mediator.Send(new GetRolesQuery());
        }

        [HttpGet("config")]
        public async Task<ActionResult<List<SystemSettingDto>>> GetConfig()
        {
            return await Mediator.Send(new GetSystemConfigQuery());
        }

        [HttpPut("config")]
        public async Task<ActionResult<bool>> UpdateConfig(UpdateSystemConfigCommand command)
        {
            return await Mediator.Send(command);
        }

        [HttpPost("notifications")]
        public async Task<ActionResult<bool>> SendNotification(SendNotificationCommand command)
        {
            return await Mediator.Send(command);
        }
    }
}
