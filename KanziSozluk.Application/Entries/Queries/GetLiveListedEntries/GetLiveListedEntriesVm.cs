using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntries
{
    public class GetLiveListedEntriesVm : PaginatedData
    {
        public List<LiveListedEntryDto> Entries { get; set; }
        public string TopicTitle { get; set; }
        public long TopicId { get; set; }
    }
}
