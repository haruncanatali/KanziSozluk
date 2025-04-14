using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Commands.Delete;
using KanziSozluk.Application.UsersPermissions.Commands.Create;
using KanziSozluk.Application.UsersPermissions.Commands.Update;
using KanziSozluk.Application.UsersPermissions.Commands.UpdateUserPermissionSp;
using KanziSozluk.Application.UsersPermissions.Queries.GetUserPermissions;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class UsersPermissionsController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetUserPermissionsVm>>> GetUserPermissions([FromQuery] GetUserPermissionsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateUserPermissionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [Route("UpdateSp")]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> UpdateSp([FromForm] UpdateUserPermissionSpCommand command)
        {
            return Ok(await Mediator.Send(command));
        }


        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateUserPermissionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteUserCommand { Id = id });
            return NoContent();
        }
    }
}
