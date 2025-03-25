using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.Topics.Queries.GetTopics
{
    public class GetTopicsQuery : IRequest<BaseResponseModel<GetTopicsVm>>
    {
        public long? CreatedBy { get; set; }
        public string? Title { get; set; }
        public long? TopicCategoryId { get; set; }
        public TopicStatus? Status { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
