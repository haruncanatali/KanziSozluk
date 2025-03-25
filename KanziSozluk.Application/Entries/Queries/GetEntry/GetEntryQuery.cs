using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Entries.Queries.GetEntry
{
    public class GetEntryQuery : IRequest<BaseResponseModel<GetEntryVm>>
    {
        public long Id { get; set; }
    }
}
