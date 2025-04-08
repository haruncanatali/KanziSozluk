using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLastLoginRecord
{
    public class GetLastLoginRecordQuery : IRequest<BaseResponseModel<GetLastLoginRecordVm>>
    {
        public long UserId { get; set; }
        public bool IsSuccessFull { get; set; }
    }
}
