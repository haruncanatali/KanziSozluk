using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Statistics.Queries.Dtos;
using MediatR;

namespace KanziSozluk.Application.Statistics.Queries.GetStatistics
{
    public class GetStatisticsQuery : IRequest<BaseResponseModel<GetStatisticsVm>>
    {
    }
}
