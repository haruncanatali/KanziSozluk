using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using MediatR;

namespace KanziSozluk.Application.Complaints.Queries.GetComplaints
{
    public class GetComplaintsQuery : IRequest<BaseResponseModel<GetComplaintsVm>>
    {
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public ComplaintStatus? ComplaintStatus { get; set; }
        public ComplaintType? ComplaintType { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public long? UserId { get; set; }
        public long? EntryId { get; set; }

        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
