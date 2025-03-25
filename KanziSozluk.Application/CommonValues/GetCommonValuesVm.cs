using KanziSozluk.Application.Common.Models;

namespace KanziSozluk.Application.CommonValues
{
    public class GetCommonValuesVm
    {
        public List<KeyValueModel> CommonValues { get; set; }
        public int Count { get; set; }
    }
}
