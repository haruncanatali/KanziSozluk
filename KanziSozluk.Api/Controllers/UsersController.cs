using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Users.Commands.Create;
using KanziSozluk.Application.Users.Commands.Delete;
using KanziSozluk.Application.Users.Commands.Update;
using KanziSozluk.Application.Users.Commands.VerifyAccount;
using KanziSozluk.Application.Users.Queries.GetUser;
using KanziSozluk.Application.Users.Queries.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class UsersController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetUsersVm>>> GetUsers([FromQuery] GetUsersQuery query
        )
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetUserVm>>> GetUser(long id)
        {
            return Ok(await Mediator.Send(new GetUserQuery { Id = id }));
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("MailVerification")]
        public async Task<ActionResult<BaseResponseModel<Unit>>> MailVerification([FromQuery] VerifyAccountCommand query)
        {
            return Ok(await Mediator.Send(query));
        }

        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateUserCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateUserCommand command)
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
