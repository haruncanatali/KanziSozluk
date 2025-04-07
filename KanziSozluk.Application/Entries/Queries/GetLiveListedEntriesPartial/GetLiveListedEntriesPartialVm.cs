using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;

namespace KanziSozluk.Application.Entries.Queries.GetLiveListedEntriesPartial
{
    public class GetLiveListedEntriesPartialVm : PaginatedData
    {
        public string TopicCategoryName { get; set; }
        public long TopicCategoryId { get; set; }
        public List<LiveListedEntryPartialDto> Entries { get; set; }
    }
}
