using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLoginRecords
{
    public class GetLoginRecordsQuery : IRequest<BaseResponseModel<GetLoginRecordsVm>>
    {
        public long? UserId { get; set; }
        public string? IpAddress { get; set; }
        public string? SessionId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
