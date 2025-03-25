using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Topics.Commands.Create;
using KanziSozluk.Application.Topics.Commands.Delete;
using KanziSozluk.Application.Topics.Commands.Update;
using KanziSozluk.Application.Topics.Queries.GetTopic;
using KanziSozluk.Application.Topics.Queries.GetTopics;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class TopicsController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetTopicsVm>>> GetTopicCategories([FromQuery] GetTopicsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetTopicVm>>> GetTopic(long id)
        {
            return Ok(await Mediator.Send(new GetTopicQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateTopicCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateTopicCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteTopicCommand { Id = id });
            return NoContent();
        }
    }
}
