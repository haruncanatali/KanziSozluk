using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.Complaints.Queries.Dtos;

namespace KanziSozluk.Application.Complaints.Queries.GetComplaints
{
    public class GetComplaintsVm : PaginatedData
    {
        public List<ComplaintDto> Complaints { get; set; }
    }
}
