using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Commands.Create;
using KanziSozluk.Application.Entries.Commands.Delete;
using KanziSozluk.Application.Entries.Commands.Update;
using KanziSozluk.Application.Entries.Queries.Dtos;
using KanziSozluk.Application.Entries.Queries.GetEntries;
using KanziSozluk.Application.Entries.Queries.GetEntry;
using KanziSozluk.Application.Entries.Queries.GetLiveListedEntries;
using KanziSozluk.Application.Entries.Queries.GetLiveListedEntriesPartial;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class EntriesController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetEntriesVm>>> GetEntries([FromQuery] GetEntriesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet]
        [Route("Live")]
        public async Task<ActionResult<BaseResponseModel<LiveListedEntryDto>>> GetLiveEntries([FromQuery] GetLiveListedEntriesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet]
        [Route("LivePartial")]
        public async Task<ActionResult<BaseResponseModel<LiveListedEntryDto>>> GetLiveEntries([FromQuery] GetLiveListedEntriesPartialQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetEntryVm>>> GetEntry(long id)
        {
            return Ok(await Mediator.Send(new GetEntryQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateEntryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateEntryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteEntryCommand { Id = id });
            return NoContent();
        }
    }
}
