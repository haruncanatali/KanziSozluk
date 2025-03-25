using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Topics.Queries.GetTopic
{
    public class GetTopicQuery : IRequest<BaseResponseModel<GetTopicVm>>
    {
        public long Id { get; set; }
    }
}
