using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Statistics.Queries.GetStatistics;
using Microsoft.AspNetCore.Mvc;

namespace KanziSozluk.Api.Controllers
{
    public class StatisticsController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResponseModel<GetStatisticsVm>>> Get()
        {
            var result = Mediator.Send(new GetStatisticsQuery());
            return Ok(result);
        }
    }
}
