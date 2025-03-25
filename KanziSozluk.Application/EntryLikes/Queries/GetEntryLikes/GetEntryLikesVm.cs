using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.EntryLikes.Queries.Dtos;

namespace KanziSozluk.Application.EntryLikes.Queries.GetEntryLikes
{
    public class GetEntryLikesVm : PaginatedData
    {
        public List<EntryLikeDto> EntryLikes { get; set; }
    }
}
