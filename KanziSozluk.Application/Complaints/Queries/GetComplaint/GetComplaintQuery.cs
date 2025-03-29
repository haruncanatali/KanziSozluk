using KanziSozluk.Application.Common.Models;
using MediatR;

namespace KanziSozluk.Application.Complaints.Queries.GetComplaint
{
    public class GetComplaintQuery : IRequest<BaseResponseModel<GetComplaintVm>>
    {
        public long Id { get; set; }
    }
}
