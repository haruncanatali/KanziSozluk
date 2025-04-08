using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Commands.Create;
using KanziSozluk.Application.LoginRecords.Commands.Delete;
using KanziSozluk.Application.LoginRecords.Commands.Update;
using KanziSozluk.Application.LoginRecords.Queries.GetLastLoginRecord;
using KanziSozluk.Application.LoginRecords.Queries.GetLoginRecord;
using KanziSozluk.Application.LoginRecords.Queries.GetLoginRecords;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class LoginRecordsController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetLoginRecordsVm>>> GetLoginRecords([FromQuery] GetLoginRecordsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet]
        [Route("LastRecord")]
        public async Task<ActionResult<BaseResponseModel<GetLastLoginRecordVm>>> GetLastLoginRecord([FromQuery] GetLastLoginRecordQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetLoginRecordVm>>> GetLoginRecord(long id)
        {
            return Ok(await Mediator.Send(new GetLoginRecordQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateLoginRecordCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateLoginRecordCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteLoginRecordCommand { Id = id });
            return NoContent();
        }
    }
}
