using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Complaints.Commands.Create;
using KanziSozluk.Application.Complaints.Commands.Delete;
using KanziSozluk.Application.Complaints.Commands.Update;
using KanziSozluk.Application.Complaints.Queries.GetComplaint;
using KanziSozluk.Application.Complaints.Queries.GetComplaints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class ComplaintsController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetComplaintsVm>>> GetComplaints([FromQuery] GetComplaintsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetComplaintVm>>> GetComplaint(long id)
        {
            return Ok(await Mediator.Send(new GetComplaintQuery { Id = id }));
        }

        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateComplaintCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateComplaintCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteComplaintCommand { Id = id });
            return NoContent();
        }
    }
}
