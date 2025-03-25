using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.EntryLikes.Queries.GetEntryLike
{
    public class GetEntryLikeQuery : IRequest<BaseResponseModel<GetEntryLikeVm>>
    {
        public long Id { get; set; }
    }
}
