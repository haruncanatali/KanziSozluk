using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.Entries.Queries.GetEntries
{
    public class GetEntriesQuery : IRequest<BaseResponseModel<GetEntriesVm>>
    {
        public long? TopicId { get; set; }
        public long? CreatedBy { get; set; }
        public long? EntryId { get; set; }
        public TopicStatus? TopicStatus { get; set; }
        public EntryStatus? EntryStatus { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
