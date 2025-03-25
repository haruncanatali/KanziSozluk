using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntries
{
    public class GetLiveListedEntriesQuery : IRequest<BaseResponseModel<GetLiveListedEntriesVm>>
    {
        public int TopicId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
