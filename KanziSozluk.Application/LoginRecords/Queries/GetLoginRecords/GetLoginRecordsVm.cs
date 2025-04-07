using KanziSozluk.Application.Common.Models;
using KanziSozluk.Application.LoginRecords.Queries.Dtos;

namespace KanziSozluk.Application.LoginRecords.Queries.GetLoginRecords
{
    public class GetLoginRecordsVm : PaginatedData
    {
        public List<LoginRecordDto> LoginRecords { get; set; }
    }
}
