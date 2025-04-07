using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLoginRecord
{
    public class GetLoginRecordQuery : IRequest<BaseResponseModel<GetLoginRecordVm>>
    {
        public long Id { get; set; }
    }
}
