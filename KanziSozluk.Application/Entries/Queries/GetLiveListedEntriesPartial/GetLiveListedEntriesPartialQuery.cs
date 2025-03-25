using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntriesPartial
{
    public class GetLiveListedEntriesPartialQuery : IRequest<BaseResponseModel<GetLiveListedEntriesPartialVm>>
    {
        public long TopicCategoryId { get; set; }
    }
}
