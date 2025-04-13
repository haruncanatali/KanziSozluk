using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Roles.Commands.Create;
using KanziSozluk.Application.Roles.Commands.Delete;
using KanziSozluk.Application.Roles.Commands.Update;
using KanziSozluk.Application.Roles.Queries.Dtos;
using KanziSozluk.Application.Roles.Queries.GetRole;
using KanziSozluk.Application.Roles.Queries.GetRoles;
using KanziSozluk.Application.Roles.Queries.GetRolesKeyValue;
using KanziSozluk.Application.Users.Queries.GetUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class RolesController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<List<RoleDto>>>> List([FromQuery] GetRolesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet]
        [Route("GetSelectModel")]
        public async Task<ActionResult<BaseResponseModel<GetRolesKeyValueVm>>> GetSelectModel([FromQuery] GetRolesKeyValueQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetRoleVm>>> GetRole(long id)
        {
            return Ok(await Mediator.Send(new GetRoleQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateRoleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<Unit>>> Update([FromForm] UpdateRoleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteRoleCommand { Id = id });
            return NoContent();
        }
    }
}
