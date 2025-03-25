using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Entries.Queries.Dtos;

namespace KanziSozluk.Application.Entries.Queries.GetEntries
{
    public class GetEntriesVm : PaginatedData
    {
        public List<EntryDto> Entries { get; set; }
    }
}
