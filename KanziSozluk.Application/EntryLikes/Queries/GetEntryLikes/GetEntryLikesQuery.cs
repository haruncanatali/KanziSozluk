using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.EntryLikes.Queries.GetEntryLikes
{
    public class GetEntryLikesQuery : IRequest<BaseResponseModel<GetEntryLikesVm>>
    {
        public long? UserId { get; set; }
        public long? EntryId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
