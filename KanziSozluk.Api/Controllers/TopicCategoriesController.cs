using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.TopicCategories.Commands.Create;
using KanziSozluk.Application.TopicCategories.Commands.Delete;
using KanziSozluk.Application.TopicCategories.Commands.Update;
using KanziSozluk.Application.TopicCategories.Queries.GetTopicCategories;
using KanziSozluk.Application.TopicCategories.Queries.GetTopicCategory;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class TopicCategoriesController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetTopicCategoriesVm>>> GetTopicCategories([FromQuery] GetTopicCategoriesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponseModel<GetTopicCategoryVm>>> GetTopicCategory(long id)
        {
            return Ok(await Mediator.Send(new GetTopicCategoryQuery { Id = id }));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Create([FromForm] CreateTopicCategoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<BaseResponseModel<long>>> Update([FromForm] UpdateTopicCategoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteTopicCategoryCommand { Id = id });
            return NoContent();
        }
    }
}
