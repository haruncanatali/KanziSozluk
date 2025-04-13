using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.EntryLikes.Commands.Create;
using KanziSozluk.Application.EntryLikes.Commands.Delete;
using KanziSozluk.Application.EntryLikes.Commands.Update;
using KanziSozluk.Application.EntryLikes.Queries.GetEntryLike;
using KanziSozluk.Application.EntryLikes.Queries.GetEntryLikes;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class EntryLikesController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetEntryLikesVm>>> GetEntryLikes([FromQuery] GetEntryLikesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetEntryLikeVm>>> GetEntryLike(long id)
        {
            return Ok(await Mediator.Send(new GetEntryLikeQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateEntryLikeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateEntryLikeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteEntryLikeCommand { Id = id });
            return NoContent();
        }
    }
}
